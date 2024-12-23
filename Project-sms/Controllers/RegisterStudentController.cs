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
            string query = "SELECT EnrollmentNumber, StudentName, DateOfBirth, Gender, BloodGroup, FathersName, MothersName, FatherOccupation, " +
                           "MotherOccupation, FamilyIncome, Mobile, Email, State, District, Pincode, Address, ImagePath, Class, SectionId,Password,EnrollmentDate " +
                           "FROM RegisterStudent WHERE EnrollmentNumber = @EnrollmentNumber";

            var parameters = new Dictionary<string, object>
{
    { "@EnrollmentNumber", id }
};

            var student = await _registerStudentDBH.ExecuteQueryAsync(query, parameters);

            if (student == null || student.Rows.Count == 0)
            {
                return NotFound(new { Message = "Student not found" });
            }

            var result = student.Rows[0];

            return Ok(new
            {
                EnrollmentNumber = Convert.ToInt32(result["EnrollmentNumber"].ToString()),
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
                Class = Convert.ToInt32(result["Class"].ToString()),
                SectionId = Convert.ToInt32(result["SectionId"].ToString()),
                Password = result["Password"].ToString(),
                EnrollmentDate = result["EnrollmentDate"].ToString()
            });
        }



        [HttpGet("GetStudentsBySectionID/{id}")]
        public async Task<IActionResult> GetStudentsBySectionID(int id)
        {
            string query = @"
        SELECT 
            rs.EnrollmentNumber, 
            rs.StudentName, 
            rs.DateOfBirth, 
            rs.Gender, 
            rs.BloodGroup, 
            rs.FathersName, 
            rs.MothersName, 
            rs.FatherOccupation, 
            rs.MotherOccupation, 
            rs.FamilyIncome, 
            rs.Mobile, 
            rs.Email, 
            s.StateName AS State, 
            d.DistrictName AS District, 
            rs.Pincode, 
            rs.Address, 
            rs.ImagePath, 
            c.ClassName AS Class, 
            sec.SectionName AS Section, 
            rs.Password, 
            rs.EnrollmentDate ,
            rs.SectionId
        FROM 
            RegisterStudent rs
        INNER JOIN 
            States s ON rs.State = s.StateId
        INNER JOIN 
            Districts d ON rs.District = d.DistrictId
        INNER JOIN 
            Classes c ON rs.Class = c.ClassId
        INNER JOIN 
            Sections sec ON rs.SectionId = sec.SectionId
        WHERE 
            rs.SectionId = @SectionId";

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
                    EnrollmentNumber = Convert.ToInt32(row["EnrollmentNumber"].ToString()),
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
                    Section = row["Section"].ToString(),
                    Password = row["Password"].ToString(),
                    EnrollmentDate = Convert.ToDateTime(row["EnrollmentDate"]),
                    SectionId =Convert.ToInt32(row["SectionId"].ToString()),
                });
            }

            return Ok(result);
        }



        [HttpDelete("DeleteStudent/{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
          
            string getImageQuery = "SELECT ImagePath FROM RegisterStudent WHERE EnrollmentNumber = @EnrollmentNumber";
            var getImageParams = new Dictionary<string, object>
    {
        { "@EnrollmentNumber", id }
    };

            var student = await _registerStudentDBH.ExecuteQueryAsync(getImageQuery, getImageParams);

            if (student == null || student.Rows.Count == 0)
            {
                return NotFound(new { Message = "Student not found" });
            }

            var imagePath = student.Rows[0]["ImagePath"].ToString();
            string deleteQuery = "DELETE FROM RegisterStudent WHERE EnrollmentNumber = @EnrollmentNumber";
            await _registerStudentDBH.ExecuteNonQueryAsync(deleteQuery, getImageParams);
            if (!string.IsNullOrEmpty(imagePath))
            {
                var uploadsFolder = _env.WebRootPath ?? _env.ContentRootPath;
                var fullImagePath = Path.Combine(uploadsFolder, "Student_images", imagePath);

                if (System.IO.File.Exists(fullImagePath))
                {
                    System.IO.File.Delete(fullImagePath);
                }
            }

            return Ok(new { Message = "Student and image deleted successfully" });
        }




        [HttpPut("EditRegisterdStudent/{id}")]
        public async Task<IActionResult> EditStudent(int id, [FromForm] RegisterStudent registerStudent)
        {
            
            string getStudentQuery = "SELECT ImagePath FROM RegisterStudent WHERE EnrollmentNumber = @EnrollmentNumber";
            var getStudentParams = new Dictionary<string, object>
    {
        { "@EnrollmentNumber", id }
    };

            var student = await _registerStudentDBH.ExecuteQueryAsync(getStudentQuery, getStudentParams);

            if (student == null || student.Rows.Count == 0)
            {
                return NotFound(new { Message = "Student not found" });
            }

            var existingImagePath = student.Rows[0]["ImagePath"].ToString();

            string newImagePath = existingImagePath;

            if (registerStudent.StudentImg != null && registerStudent.StudentImg.Length > 0)
            {
                var uploadsFolder = _env.WebRootPath ?? _env.ContentRootPath;
                uploadsFolder = Path.Combine(uploadsFolder, "Student_images");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }
                var uniqueFileName = Guid.NewGuid().ToString() + "_" + registerStudent.StudentImg.FileName;
                var newFilePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(newFilePath, FileMode.Create))
                {
                    await registerStudent.StudentImg.CopyToAsync(stream);
                }

                newImagePath = uniqueFileName;

                if (!string.IsNullOrEmpty(existingImagePath))
                {
                    var oldFilePath = Path.Combine(uploadsFolder, existingImagePath);
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }
            }
            string updateQuery = "UPDATE RegisterStudent SET StudentName = @StudentName, DateOfBirth = @DateOfBirth, Gender = @Gender, BloodGroup = @BloodGroup, " +
                                 "FathersName = @FathersName, MothersName = @MothersName, FatherOccupation = @FatherOccupation, MotherOccupation = @MotherOccupation, " +
                                 "FamilyIncome = @FamilyIncome, Mobile = @Mobile, Email = @Email, State = @State, District = @District, Pincode = @Pincode, " +
                                 "Address = @Address, ImagePath = @ImagePath, Class = @Class, SectionId = @SectionId " +
                                 "WHERE EnrollmentNumber = @EnrollmentNumber";

            var updateParams = new Dictionary<string, object>
    {
        { "@EnrollmentNumber", id },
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
        { "@ImagePath", newImagePath },
        { "@Class", registerStudent.Class },
        { "@SectionId", registerStudent.SectionId }
    };

            await _registerStudentDBH.ExecuteNonQueryAsync(updateQuery, updateParams);

            return Ok(new { Message = "Student updated successfully", ImagePath = newImagePath });
        }



        [HttpGet("GetStudentByIdAllDetails/{enrollmentNumber}")]
        public async Task<IActionResult> GetStudentByIdAllDetails(int enrollmentNumber)
        {
            string query = @"
    SELECT 
        rs.EnrollmentNumber, 
        rs.StudentName, 
        rs.DateOfBirth, 
        rs.Gender, 
        rs.BloodGroup, 
        rs.FathersName, 
        rs.MothersName, 
        rs.FatherOccupation, 
        rs.MotherOccupation, 
        rs.FamilyIncome, 
        rs.Mobile, 
        rs.Email, 
        s.StateName AS State, 
        d.DistrictName AS District, 
        rs.Pincode, 
        rs.Address, 
        rs.ImagePath, 
        c.ClassName AS Class, 
        sec.SectionName AS Section, 
        rs.Password, 
        rs.EnrollmentDate,
        rs.SectionId
    FROM 
        RegisterStudent rs
    INNER JOIN 
        States s ON rs.State = s.StateId
    INNER JOIN 
        Districts d ON rs.District = d.DistrictId
    INNER JOIN 
        Classes c ON rs.Class = c.ClassId
    INNER JOIN 
        Sections sec ON rs.SectionId = sec.SectionId
    WHERE 
        rs.EnrollmentNumber = @EnrollmentNumber";

            var parameters = new Dictionary<string, object>
    {
        { "@EnrollmentNumber", enrollmentNumber }
    };

            var student = await _registerStudentDBH.ExecuteQueryAsync(query, parameters);

            if (student == null || student.Rows.Count == 0)
            {
                return NotFound(new { Message = "No student found with this Enrollment Number" });
            }

            var row = student.Rows[0];
            var result = new
            {
                EnrollmentNumber = Convert.ToInt32(row["EnrollmentNumber"]),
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
                Section = row["Section"].ToString(),
                Password = row["Password"].ToString(),
                EnrollmentDate = Convert.ToDateTime(row["EnrollmentDate"]),
                SectionId = Convert.ToInt32(row["SectionId"])
            };

            return Ok(result);
        }



    }
}
