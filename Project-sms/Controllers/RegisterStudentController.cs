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

        [HttpPost("register")]
        public async Task<IActionResult> RegisterStudents([FromForm] RegisterStudent registerStudent)
        {
            if (registerStudent.StudentImg == null || registerStudent.StudentImg.Length == 0)
            {
                return BadRequest("Course image is required.");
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

            return Ok(new { Message = "Course created successfully", ImagePath = uniqueFileName });
        }
    }
}

