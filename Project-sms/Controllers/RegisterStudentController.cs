using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;
using System.Data;

namespace Project_sms.Controllers
{
  
    [ApiController]
    public class RegisterStudentController : ControllerBase
    {
        private readonly RegisterStudentDBH _registerStudentDBH;
        private readonly IWebHostEnvironment _env;

        public RegisterStudentController(RegisterStudentDBH registerStudentDBH, IWebHostEnvironment env)
        {
            _registerStudentDBH = registerStudentDBH;
            _env = env;
        }

       
        [HttpPost("RegisterStudent")]
        public async Task<IActionResult> RegisterStudents([FromForm] RegisterStudent registerStudent)
        {
            if (registerStudent.StudentImg == null || registerStudent.StudentImg.Length == 0)
            {
                return BadRequest("Student image is required.");
            }

            var uploadsFolder = _env.WebRootPath ?? _env.ContentRootPath;
            uploadsFolder = Path.Combine(uploadsFolder, "Student_images");

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var uniqueFileName = Guid.NewGuid().ToString() + "_" + registerStudent.StudentImg.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await registerStudent.StudentImg.CopyToAsync(stream);
            }

            string query = "INSERT INTO RegisterStudent ( StudentName,DateOfBirth,Gender,BloodGroup,FathersName,MothersName,FatherOccupation,    MotherOccupation,   " +
                "FamilyIncome,    Mobile,   Email,   State, " +
                "  District,   Pincode,   Address,   ImagePath,   Class,  " +
                "  SectionId) " +
                "VALUES (@StudentName, @DateOfBirth, @Gender,@BloodGroup, @FathersName," +
                " @MothersName, @FatherOccupation,@MotherOccupation,@FamilyIncome,@Mobile, @Email," +
                " @State,@District, @Pincode, @Address," +
                "@ImagePath, @Class, @SectionId)";

            var parameters = new Dictionary<string, object>
            {
                { "@StudentName", registerStudent.StudentName },
                { "@DateOfBirth", registerStudent.DateOfBirth },
                { "@Gender", registerStudent.Gender },
                { "@BloodGroup", registerStudent.BloodGroup },
                { "@FathersName", registerStudent.FathersName },
                { "@MothersName", registerStudent.MothersName },
                { "@FatherOccupation", registerStudent.FatherOccupation },
                { "@MotherOccupation", registerStudent.MotherOccupation },
                { "@FamilyIncome", registerStudent.FamilyIncome },
                { "@Mobile", registerStudent.Mobile },
                { "@Email", registerStudent.Email },
                { "@State", registerStudent.State },
                { "@District", registerStudent.District },
                { "@Pincode", registerStudent.Pincode },
                { "@Address", registerStudent.Address },
                { "@ImagePath", uniqueFileName },
                { "@Class", registerStudent.Class },
                { "@SectionId", registerStudent.SectionId },
            };

            await _registerStudentDBH.ExecuteNonQueryAsync(query, parameters);

            return Ok(new { Message = "Student registered successfully", ImagePath = uniqueFileName });
        }




        [HttpGet("GetStudentByID{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            string query = "SELECT StudentID, StudentName, DateOfBirth, Gender, BloodGroup, FathersName, MothersName, FatherOccupation, " +
                           "MotherOccupation, FamilyIncome, Mobile, Email, State, District, Pincode, Address, ImagePath, Class, SectionId,Password,EnrollmentDate " +
                           "FROM RegisterStudent WHERE StudentID = @StudentID";

            var parameters = new Dictionary<string, object>
    {
        { "@StudentID", id }
    };

            var student = await _registerStudentDBH.ExecuteQueryAsync(query, parameters);

            if (student == null || student.Rows.Count == 0)
            {
                return NotFound(new { Message = "Student not found" });
            }

            var result = student.Rows[0]; 

            return Ok(new
            {
                StudentID = Convert.ToInt32(result["StudentID"].ToString()),
                StudentName = result["StudentName"].ToString(),
                DateOfBirth = Convert.ToDateTime(result["DateOfBirth"]),
                Gender = result["Gender"].ToString(),
                BloodGroup = result["BloodGroup"].ToString(),
                FathersName = result["FathersName"].ToString(),
                MothersName = result["MothersName"].ToString(),
                FatherOccupation = result["FatherOccupation"].ToString(),
                MotherOccupation = result["MotherOccupation"].ToString(),
                FamilyIncome = Convert.ToDecimal(result["FamilyIncome"]),
                Mobile = result["Mobile"].ToString(),
                Email = result["Email"].ToString(),
                State = result["State"].ToString(),
                District = result["District"].ToString(),
                Pincode = result["Pincode"].ToString(),
                Address = result["Address"].ToString(),
                ImagePath = result["ImagePath"].ToString(),
                Class = result["Class"].ToString(),
                SectionId = Convert.ToInt32(result["SectionId"].ToString()),
                Password = result["Password"].ToString(),
                EnrollmentDate = result["EnrollmentDate"].ToString()
            });
        }


        [HttpGet("GetStudentsBySectionID{id}")]
        public async Task<IActionResult> GetStudentsBySectionID(int id)
        {
            string query = "SELECT StudentID, StudentName, DateOfBirth, Gender, BloodGroup, FathersName, MothersName, FatherOccupation, " +
                           "MotherOccupation, FamilyIncome, Mobile, Email, State, District, Pincode, Address, ImagePath, Class, SectionId,Password,EnrollmentDate " +
                           "FROM RegisterStudent WHERE SectionId = @SectionId";

            var parameters = new Dictionary<string, object>
    {
        { "@SectionId", id }
    };

            var students = await _registerStudentDBH.ExecuteQueryAsync(query, parameters);

            if (students == null || students.Rows.Count == 0)
            {
                return NotFound(new { Message = "No students found for this section" });
            }

            var result = new List<object>();

            foreach (DataRow row in students.Rows)
            {
                result.Add(new
                {
                    StudentID= Convert.ToInt32(row["StudentID"].ToString()),
                    StudentName = row["StudentName"].ToString(),
                    DateOfBirth = Convert.ToDateTime(row["DateOfBirth"]),
                    Gender = row["Gender"].ToString(),
                    BloodGroup = row["BloodGroup"].ToString(),
                    FathersName = row["FathersName"].ToString(),
                    MothersName = row["MothersName"].ToString(),
                    FatherOccupation = row["FatherOccupation"].ToString(),
                    MotherOccupation = row["MotherOccupation"].ToString(),
                    FamilyIncome = Convert.ToDecimal(row["FamilyIncome"]),
                    Mobile = row["Mobile"].ToString(),
                    Email = row["Email"].ToString(),
                    State = row["State"].ToString(),
                    District = row["District"].ToString(),
                    Pincode = row["Pincode"].ToString(),
                    Address = row["Address"].ToString(),
                    ImagePath = row["ImagePath"].ToString(),
                    Class = row["Class"].ToString(),
                    SectionId = Convert.ToInt32(row["SectionId"].ToString()),
                    Password = row["Password"].ToString(),
                    EnrollmentDate = row["EnrollmentDate"].ToString()
                });
            }

            return Ok(result);
        }




    }
}
