using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    [Route("api/[controller]")]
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

        // POST: api/RegisterStudent/register
        [HttpPost("register")]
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
                "  Section) " +
                "VALUES (@StudentName, @DateOfBirth, @Gender,@BloodGroup, @FathersName," +
                " @MothersName, @FatherOccupation,@MotherOccupation,@FamilyIncome,@Mobile, @Email," +
                " @State,@District, @Pincode, @Address," +
                "@ImagePath, @Class, @Section)";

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
                { "@Section", registerStudent.Section },
            };

            await _registerStudentDBH.ExecuteNonQueryAsync(query, parameters);

            return Ok(new { Message = "Student registered successfully", ImagePath = uniqueFileName });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            string query = "SELECT StudentName, DateOfBirth, Gender, BloodGroup, FathersName, MothersName, FatherOccupation, " +
                           "MotherOccupation, FamilyIncome, Mobile, Email, State, District, Pincode, Address, ImagePath, Class, Section " +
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

            var result = student.Rows[0]; // Assuming only one row is returned.

            return Ok(new
            {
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
                Section = result["Section"].ToString()
            });
        }





        [HttpGet("GetRegisterdStudents")]
        public async Task<IActionResult> GetStudents()
        {
            // Define the SQL query to fetch all records from the RegisterStudent table
            string query = "SELECT * FROM RegisterStudent";

            // Execute the query and get the data
            var students = await _registerStudentDBH.ExecuteQueryAsync(query, null);

            // Return the data as a JSON response
            return Ok(students);
        }


    }
}
