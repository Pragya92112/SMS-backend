using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {
        private readonly TeacherDBH _teacherDBH;
        private readonly IWebHostEnvironment _env;

        public TeacherController(TeacherDBH teacherDBH, IWebHostEnvironment env)
        {
            _teacherDBH = teacherDBH;
            _env = env;
        }


        [HttpPost("RegisterTeacher")]
        public async Task<IActionResult> RegisterTeacher([FromForm] CreateTeacher teacher)
        {
            if (teacher.ImagePath == null || teacher.ImagePath.Length == 0)
            {
                return BadRequest("Teacher image is required.");
            }

            var uploadsFolder = _env.WebRootPath ?? _env.ContentRootPath;
            uploadsFolder = Path.Combine(uploadsFolder, "Teacher_images");

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var uniqueFileName = Guid.NewGuid().ToString() + "_" + teacher.ImagePath.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await teacher.ImagePath.CopyToAsync(stream);
            }

            string query = "INSERT INTO AddTeachers ( Name,ImagePath,Gender,DOB,Email,Contact,State,District,   " +
                "Pincode,    StreetAddress,   Qualification,   TeachClasses, " +
                "  TeachSubject,   ExperienceOfTeaching,   AdditionalText) " +
                "VALUES (@Name, @ImagePath, @Gender,@DOB, @Email," +
                " @Contact, @State,@District,@Pincode,@StreetAddress, @Qualification," +
                " @TeachClasses,@TeachSubject, @ExperienceOfTeaching, @AdditionalText)";

            var parameters = new Dictionary<string, object>
            {
                { "@Name", teacher.Name},
                { "@ImagePath", uniqueFileName },
                { "@Gender", teacher.Gender },
                { "@DOB", teacher.DOB },
                { "@Email", teacher.Email },
                { "@Contact", teacher.Contact },
                { "@State", teacher.State },
                { "@District", teacher.District },
                { "@Pincode", teacher.Pincode },
                { "@StreetAddress", teacher.StreetAddress },
                { "@Qualification", teacher.Qualification },
                { "@TeachClasses", teacher.TeachClasses },
                { "@TeachSubject", teacher.TeachSubject },
                { "@ExperienceOfTeaching", teacher.ExperienceOfTeaching },
                { "@AdditionalText", teacher.AdditionalText },

            };

            await _teacherDBH.ExecuteNonQueryAsync(query, parameters);

            return Ok(new { Message = "Teacher registered successfully", ImagePath = uniqueFileName });
        }

        [HttpGet("GetTeacherByID{id}")]
        public async Task<IActionResult>GetTeacherById(int id)
        { 

            string query = "SELECT EnrollmentNumber, Name, ImagePath, Gender, DOB, Email, Contact, State ,District,Pincode, StreetAddress, Qualification, TeachClasses, TeachSubject, ExperienceOfTeaching, AdditionalText FROM AddTeachers WHERE EnrollmentNumber = @EnrollmentNumber";

            var parameters = new Dictionary<string, object>
{
    { "@EnrollmentNumber", id }
};

            var teacher = await _teacherDBH.ExecuteQueryAsync(query, parameters);

            if (teacher == null || teacher.Rows.Count == 0)
            {
                return NotFound(new { Message = "Teacher not found" });
            }

            var result = teacher.Rows[0];

            return Ok(new
            {
                EnrollmentNumber = Convert.ToInt32(result["EnrollmentNumber"].ToString()),
                Name = result["Name"].ToString(),
                ImagePath = result["ImagePath"].ToString(),
                Gender = result["Gender"].ToString(),
                DOB = Convert.ToDateTime(result["DOB"]),
                Email = result["Email"].ToString(),
                Contact = result["Contact"].ToString(),
                State = result["State"].ToString(),
                District = result["District"].ToString(),
                Pincode = result["Pincode"].ToString(),
                StreetAddress = result["StreetAddress"].ToString(),
                Qualification = result["Qualification"].ToString(),
                TeachClasses = result["TeachClasses"].ToString(),
                TeachSubject = result["TeachSubject"].ToString(),
                ExperienceOfTeaching = result["ExperienceOfTeaching"].ToString(),
                AdditionalText = result["AdditionalText"].ToString(),


            });
        }




    }
}
