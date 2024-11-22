//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Project_sms.Data;
//using Project_sms.DataBase_Helper;
//using System.Data;

//namespace Project_sms.Controllers
//{
//    [ApiController]
//    public class AdminController : ControllerBase
//    {
//        private readonly CreateAdminDBH _createAdminDBH;
//        private readonly IWebHostEnvironment _env;

//        public AdminController(CreateAdminDBH createAdminDBH, IWebHostEnvironment env)
//        {
//            _createAdminDBH = createAdminDBH;
//            _env = env;
//        }


//        [HttpPost("RegisterAdmind")]
//        public async Task<IActionResult> RegisterTeacher([FromForm] CreateAdmin admin)
//        {
//            if (admin.ImagePath == null || admin.ImagePath.Length == 0)
//            {
//                return BadRequest("Admin image is required.");
//            }

//            var uploadsFolder = _env.WebRootPath ?? _env.ContentRootPath;
//            uploadsFolder = Path.Combine(uploadsFolder, "Admin_images");

//            if (!Directory.Exists(uploadsFolder))
//            {
//                Directory.CreateDirectory(uploadsFolder);
//            }

//            var uniqueFileName = Guid.NewGuid().ToString() + "_" + admin.ImagePath.FileName;
//            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

//            using (var stream = new FileStream(filePath, FileMode.Create))
//            {
//                await admin.ImagePath.CopyToAsync(stream);
//            }

//            string query = "INSERT INTO Admin ( Name,ImagePath,Gender,DOB,Email,Contact,State,District,   " +
//                "Pincode) " +
//                "VALUES (@Name, @ImagePath, @Gender,@DOB, @Email," +
//                " @Contact, @State,@District,@Pincode)";

//            var parameters = new Dictionary<string, object>
//            {
//                { "@Name", admin.Name},
//                { "@ImagePath", uniqueFileName },
//                { "@Gender", admin.Gender },
//                { "@DOB", admin.DOB },
//                { "@Email", admin.Email },
//                { "@Contact", admin.Contact },
//                { "@State", admin.State },
//                { "@District", admin.District },
//                { "@Pincode", admin.Pincode },
//            };

//            await _createAdminDBH.ExecuteNonQueryAsync(query, parameters);

//            return Ok(new { Message = "Admin registered successfully", ImagePath = uniqueFileName });
//        }

//        [HttpGet("GetAdminByID{id}")]
//        public async Task<IActionResult>GetAdminById(int id)
//        {

//            string query = "SELECT EnrollmentNumber, Name, ImagePath, Gender, DOB," +
//                " Email, Contact, State ,District,Pincode, "+
//                "Password,CreatedDate FROM Admin WHERE EnrollmentNumber = @EnrollmentNumber";

//            var parameters = new Dictionary<string, object>
//{
//           { "@EnrollmentNumber", id }
//};

//            var admin = await _createAdminDBH.ExecuteQueryAsync(query, parameters);

//            if (admin == null || admin.Rows.Count == 0)
//            {
//                return NotFound(new { Message = "Admin not found" });
//            }

//            var result = admin.Rows[0];

//            return Ok(new
//            {
//                EnrollmentNumber = Convert.ToInt32(result["EnrollmentNumber"].ToString()),
//                Name = result["Name"].ToString(),
//                ImagePath = result["ImagePath"].ToString(),
//                Gender = result["Gender"].ToString(),
//                DOB = Convert.ToDateTime(result["DOB"]),
//                Email = result["Email"].ToString(),
//                Contact = result["Contact"].ToString(),
//                State = result["State"].ToString(),
//                District = result["District"].ToString(),
//                Pincode = result["Pincode"].ToString(),
//                Password = result["Password"].ToString(),
//                CreatedDate = result["CreatedDate"].ToString(),


//            });
//        }


//        [HttpDelete("DeleteAdminsfs/{id}")]
//        public async Task<IActionResult> DeleteAdmin(int id)
//        {

//            string getImageQuery = "SELECT ImagePath FROM Admin WHERE EnrollmentNumber = @EnrollmentNumber";
//            var getImageParams = new Dictionary<string, object>
//    {
//        { "@EnrollmentNumber", id }
//    };

//            var admin = await _createAdminDBH.ExecuteQueryAsync(getImageQuery, getImageParams);

//            if (admin == null || admin.Rows.Count == 0)
//            {
//                return NotFound(new { Message = "Admin not found" });
//            }

//            var imagePath = admin.Rows[0]["ImagePath"].ToString();
//            string deleteQuery = "DELETE FROM Admin WHERE EnrollmentNumber = @EnrollmentNumber";
//            await _createAdminDBH.ExecuteNonQueryAsync(deleteQuery, getImageParams);
//            if (!string.IsNullOrEmpty(imagePath))
//            {
//                var uploadsFolder = _env.WebRootPath ?? _env.ContentRootPath;
//                var fullImagePath = Path.Combine(uploadsFolder, "Admin_images", imagePath);

//                if (System.IO.File.Exists(fullImagePath))
//                {
//                    System.IO.File.Delete(fullImagePath);
//                }
//            }

//            return Ok(new { Message = "Admin and image deleted successfully" });
//        }





//        [HttpPut("EditRegisterdAdmin/{id}")]
//        public async Task<IActionResult>EditAdmin(int id, [FromForm] CreateAdmin admin)
//        {

//            string getStudentQuery = "SELECT ImagePath FROM Admin WHERE EnrollmentNumber = @EnrollmentNumber";
//            var getStudentParams = new Dictionary<string, object>
//    {
//        { "@EnrollmentNumber", id }
//    };

//            var student = await _createAdminDBH.ExecuteQueryAsync(getStudentQuery, getStudentParams);

//            if (student == null || student.Rows.Count == 0)
//            {
//                return NotFound(new { Message = "Admin not found" });
//            }

//            var existingImagePath = student.Rows[0]["ImagePath"].ToString();

//            string newImagePath = existingImagePath;

//            if (admin.ImagePath != null && admin.ImagePath.Length > 0)
//            {
//                var uploadsFolder = _env.WebRootPath ?? _env.ContentRootPath;
//                uploadsFolder = Path.Combine(uploadsFolder, "Admin_images");

//                if (!Directory.Exists(uploadsFolder))
//                {
//                    Directory.CreateDirectory(uploadsFolder);
//                }
//                var uniqueFileName = Guid.NewGuid().ToString() + "_" + admin.ImagePath.FileName;
//                var newFilePath = Path.Combine(uploadsFolder, uniqueFileName);

//                using (var stream = new FileStream(newFilePath, FileMode.Create))
//                {
//                    await admin.ImagePath.CopyToAsync(stream);
//                }

//                newImagePath = uniqueFileName;

//                if (!string.IsNullOrEmpty(existingImagePath))
//                {
//                    var oldFilePath = Path.Combine(uploadsFolder, existingImagePath);
//                    if (System.IO.File.Exists(oldFilePath))
//                    {
//                        System.IO.File.Delete(oldFilePath);
//                    }
//                }
//            }
//            string updateQuery = "UPDATE Admin SET Name = @Name, ImagePath = @ImagePath, Gender = @Gender, DOB = @DOB, " +
//                "Email = @Email,Contact=@Contact,State=@State,District=@District,Pincode=@Pincode WHERE EnrollmentNumber = @EnrollmentNumber";



//            var updateParams = new Dictionary<string, object>
//    {
//        { "@EnrollmentNumber", id },
//        { "@Name", admin.Name },
//        { "@ImagePath", newImagePath },
//        { "@Gender", admin.Gender },
//        { "@DOB", admin.DOB },
//        { "@Email", admin.Email },
//        { "@Contact", admin.Contact },
//        { "@State", admin.State },
//        { "@District", admin.District },
//        { "@Pincode", admin.Pincode },
//    };

//            await _createAdminDBH.ExecuteNonQueryAsync(updateQuery, updateParams);

//            return Ok(new { Message = "Admin updated successfully", ImagePath = newImagePath });
//        }





//        [HttpGet("GetAdminsf")]
//        public async Task<IActionResult> GetTeachers()
//        {
//            string query = "SELECT EnrollmentNumber, Name, ImagePath, Gender, DOB, " +
//                           "Email, Contact, State, District, Pincode, " +
//                           "Password, CreatedDate FROM Admin";

//            var parameters = new Dictionary<string, object>();

//            var teacherData = await _createAdminDBH.ExecuteQueryAsync(query, parameters);

//            if (teacherData == null || teacherData.Rows.Count == 0)
//            {
//                return NotFound(new { Message = "No Admin found" });
//            }


//            var teachersList = new List<object>();


//            foreach (DataRow row in teacherData.Rows)
//            {
//                var teacher = new
//                {
//                    EnrollmentNumber = Convert.ToInt32(row["EnrollmentNumber"].ToString()),
//                    Name = row["Name"].ToString(),
//                    ImagePath = row["ImagePath"].ToString(),
//                    Gender = row["Gender"].ToString(),
//                    DOB = Convert.ToDateTime(row["DOB"]),
//                    Email = row["Email"].ToString(),
//                    Contact = row["Contact"].ToString(),
//                    State = row["State"].ToString(),
//                    District = row["District"].ToString(),
//                    Pincode = row["Pincode"].ToString(),
//                    Password = row["Password"].ToString(),
//                    CreatedDate = row["CreatedDate"].ToString(),
//                };

//                teachersList.Add(teacher);
//            }

//            return Ok(teachersList);
//        }



//        [HttpGet("GetAdminByIdAllDetailssdfs/{enrollmentNumber}")]
//        public async Task<IActionResult>GetAdminById(string enrollmentNumber)
//        {
//            string query = @"
//    SELECT 
//        at.EnrollmentNumber, 
//        at.Name, 
//        at.DOB, 
//        at.Gender, 
//        at.Email, 
//        at.Contact, 
//        s.StateName AS State, 
//        d.DistrictName AS District, 
//        at.Pincode,  
//        at.Password, 
//        at.CreatedDate
//    FROM 
//        Admin at
//    LEFT JOIN 
//        States s ON at.State = s.StateId
//    LEFT JOIN 
//        Districts d ON at.District = d.DistrictId
//    WHERE 
//        at.EnrollmentNumber = @EnrollmentNumber";

//            var parameters = new Dictionary<string, object>
//    {
//        { "@EnrollmentNumber", enrollmentNumber }
//    };

//            var teachers = await _createAdminDBH.ExecuteQueryAsync(query, parameters);

//            if (teachers == null || teachers.Rows.Count == 0)
//            {
//                return NotFound(new { Message = "No Admin found with this Enrollment Number" });
//            }

//            var result = teachers.AsEnumerable().Select(row => new
//            {
//                EnrollmentNumber = row["EnrollmentNumber"].ToString(),
//                Name = row["Name"].ToString(),
//                DOB = Convert.ToDateTime(row["DOB"]),
//                Gender = row["Gender"].ToString(),
//                Email = row["Email"].ToString(),
//                Contact = row["Contact"].ToString(),
//                State = row["State"].ToString(),
//                District = row["District"].ToString(),
//                Pincode = row["Pincode"].ToString(),
//                ImagePath = row["ImagePath"].ToString(),
//                Password = row["Password"].ToString(),
//                CreatedDate = Convert.ToDateTime(row["CreatedDate"])
//            });

//            return Ok(result.FirstOrDefault());
//        }

//    }
//}
