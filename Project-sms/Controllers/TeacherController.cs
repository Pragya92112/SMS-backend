using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;
using System.Data;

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

            string query = "SELECT EnrollmentNumber, Name, ImagePath, Gender, DOB," +
                " Email, Contact, State ,District,Pincode, StreetAddress, Qualification," +
                " TeachClasses, TeachSubject, ExperienceOfTeaching, AdditionalText," +
                "Password,CreatedDate FROM AddTeachers WHERE EnrollmentNumber = @EnrollmentNumber";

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
                Password = result["Password"].ToString(),
                CreatedDate = result["CreatedDate"].ToString(),


            });
        }

      



        [HttpDelete("DeleteTeacher/{id}")]
        public async Task<IActionResult>DeleteTeacher(int id)
        {

            string getImageQuery = "SELECT ImagePath FROM AddTeachers WHERE EnrollmentNumber = @EnrollmentNumber";
            var getImageParams = new Dictionary<string, object>
    {
        { "@EnrollmentNumber", id }
    };

            var teacher = await _teacherDBH.ExecuteQueryAsync(getImageQuery, getImageParams);

            if (teacher == null || teacher.Rows.Count == 0)
            {
                return NotFound(new { Message = "Student not found" });
            }

            var imagePath = teacher.Rows[0]["ImagePath"].ToString();
            string deleteQuery = "DELETE FROM AddTeachers WHERE EnrollmentNumber = @EnrollmentNumber";
            await _teacherDBH.ExecuteNonQueryAsync(deleteQuery, getImageParams);
            if (!string.IsNullOrEmpty(imagePath))
            {
                var uploadsFolder = _env.WebRootPath ?? _env.ContentRootPath;
                var fullImagePath = Path.Combine(uploadsFolder, "Teacher_images", imagePath);

                if (System.IO.File.Exists(fullImagePath))
                {
                    System.IO.File.Delete(fullImagePath);
                }
            }

            return Ok(new { Message = "Teacher and image deleted successfully" });
        }



        [HttpPut("EditRegisterdTeacher/{id}")]
        public async Task<IActionResult> EditTeacher(int id, [FromForm] CreateTeacher teacher)
        {

            string getStudentQuery = "SELECT ImagePath FROM AddTeachers WHERE EnrollmentNumber = @EnrollmentNumber";
            var getStudentParams = new Dictionary<string, object>
    {
        { "@EnrollmentNumber", id }
    };

            var student = await _teacherDBH.ExecuteQueryAsync(getStudentQuery, getStudentParams);

            if (student == null || student.Rows.Count == 0)
            {
                return NotFound(new { Message = "Teacher not found" });
            }

            var existingImagePath = student.Rows[0]["ImagePath"].ToString();

            string newImagePath = existingImagePath;

            if (teacher.ImagePath != null && teacher.ImagePath.Length > 0)
            {
                var uploadsFolder = _env.WebRootPath ?? _env.ContentRootPath;
                uploadsFolder = Path.Combine(uploadsFolder, "Teacher_images");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }
                var uniqueFileName = Guid.NewGuid().ToString() + "_" + teacher.ImagePath.FileName;
                var newFilePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(newFilePath, FileMode.Create))
                {
                    await teacher.ImagePath.CopyToAsync(stream);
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
            string updateQuery = "UPDATE AddTeachers SET Name = @Name, ImagePath = @ImagePath, Gender = @Gender, DOB = @DOB, " +
                "Email = @Email,Contact=@Contact,State=@State,District=@District,Pincode=@Pincode,StreetAddress=@StreetAddress,Qualification=@Qualification,TeachClasses=@TeachClasses,TeachSubject=@TeachSubject,ExperienceOfTeaching=@ExperienceOfTeaching,AdditionalText=@AdditionalText WHERE EnrollmentNumber = @EnrollmentNumber";

                                

            var updateParams = new Dictionary<string,object>
    {
        { "@EnrollmentNumber", id },
        { "@Name", teacher.Name },
        { "@ImagePath", newImagePath },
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

            await _teacherDBH.ExecuteNonQueryAsync(updateQuery, updateParams);

            return Ok(new { Message = "Teacher updated successfully", ImagePath = newImagePath });
        }



        [HttpGet("GetTeachers")]
        public async Task<IActionResult> GetTeachers()
        {
            string query = "SELECT EnrollmentNumber, Name, ImagePath, Gender, DOB, " +
                           "Email, Contact, State, District, Pincode, StreetAddress, Qualification, " +
                           "TeachClasses, TeachSubject, ExperienceOfTeaching, AdditionalText, " +
                           "Password, CreatedDate FROM AddTeachers";

            var parameters = new Dictionary<string, object>();

            var teacherData = await _teacherDBH.ExecuteQueryAsync(query, parameters);

            if (teacherData == null || teacherData.Rows.Count == 0)
            {
                return NotFound(new { Message = "No teachers found" });
            }

         
            var teachersList = new List<object>();

      
            foreach (DataRow row in teacherData.Rows)
            {
                var teacher = new
                {
                    EnrollmentNumber = Convert.ToInt32(row["EnrollmentNumber"].ToString()),
                    Name = row["Name"].ToString(),
                    ImagePath = row["ImagePath"].ToString(),
                    Gender = row["Gender"].ToString(),
                    DOB = Convert.ToDateTime(row["DOB"]),
                    Email = row["Email"].ToString(),
                    Contact = row["Contact"].ToString(),
                    State = row["State"].ToString(),
                    District = row["District"].ToString(),
                    Pincode = row["Pincode"].ToString(),
                    StreetAddress = row["StreetAddress"].ToString(),
                    Qualification = row["Qualification"].ToString(),
                    TeachClasses = row["TeachClasses"].ToString(),
                    TeachSubject = row["TeachSubject"].ToString(),
                    ExperienceOfTeaching = row["ExperienceOfTeaching"].ToString(),
                    AdditionalText = row["AdditionalText"].ToString(),
                    Password = row["Password"].ToString(),
                    CreatedDate = row["CreatedDate"].ToString(),
                };

                teachersList.Add(teacher);
            }

            return Ok(teachersList);
        }






        [HttpGet("GetTeacherByIDStateName{ids}")]
        public async Task<IActionResult> GetTeacherByIdstate(int ids)
        {
            string query = @"
        SELECT 
            at.EnrollmentNumber, 
            at.Name, 
            at.DOB, 
            at.Gender, 
            at.Email, 
            at.Contact, 
            s.StateName AS State, 
            d.DistrictName AS District, 
            at.Pincode, 
            at.StreetAddress AS Address, 
            at.ImagePath,  
            at.TeachSubject, 
            at.ExperienceOfTeaching, 
            at.Qualification, 
            at.AdditionalText, 
            at.Password, 
            at.CreatedDate
        FROM 
            AddTeachers at
        LEFT JOIN 
            States s ON at.State = s.StateId
        LEFT JOIN 
            Districts d ON at.District = d.DistrictId
        WHERE 
            at.EnrollmentNumber = @EnrollmentNumber";

            var parameters = new Dictionary<string, object>
    {
        { "@EnrollmentNumber", ids }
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
                StreetAddress = result["Address"].ToString(),
                Qualification = result["Qualification"].ToString(),
                TeachClasses = result["TeachClasses"].ToString(),
                TeachSubject = result["TeachSubject"].ToString(),
                ExperienceOfTeaching = result["ExperienceOfTeaching"].ToString(),
                AdditionalText = result["AdditionalText"].ToString(),
                Password = result["Password"].ToString(),
                CreatedDate = result["CreatedDate"].ToString(),
            });
        }


    }
}
