using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;
using System.Data;
using System.Data.SqlClient;
using System.Transactions;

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

            // Save Student Image
            var uniqueFileName = Guid.NewGuid().ToString() + "_" + registerStudent.StudentImg.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await registerStudent.StudentImg.CopyToAsync(stream);
            }

            // Handle other document images if they are uploaded
            string studentBirthCertificatePath = await SaveFile(registerStudent.StudentBirthCertificate, "BirthCertificates");
            string studentAadharImgPath = await SaveFile(registerStudent.StudentAadharImg, "AadharImages");
            string fathersImgPath = await SaveFile(registerStudent.FathersImg, "FathersImages");
            string fathersDocumentImgPath = await SaveFile(registerStudent.FathersDocumentImg, "FathersDocuments");
            string mothersImgPath = await SaveFile(registerStudent.MothersImg, "MothersImages");
            string mothersDocumentImgPath = await SaveFile(registerStudent.MothersDocumentImg, "MothersDocuments");

            string query = @"INSERT INTO RegisterStudent 
                        (StudentName, DateOfBirth, Gender, BloodGroup, FathersName, MothersName, FatherOccupation, 
                         MotherOccupation, FamilyIncome, Mobile, AlternateMobile, Email, State, District, Pincode, 
                         Address, ImagePath, Class, SectionId, Caste, AcademicYear, FathersDOB, MothersDOB, 
                         StudentBirthCertificate, StudentAadharImg, FathersImg, FathersDocumentImg, 
                         MothersImg, MothersDocumentImg) 
                     VALUES 
                        (@StudentName, @DateOfBirth, @Gender, @BloodGroup, @FathersName, @MothersName, @FatherOccupation, 
                         @MotherOccupation, @FamilyIncome, @Mobile, @AlternateMobile, @Email, @State, @District, @Pincode, 
                         @Address, @ImagePath, @Class, @SectionId, @Caste, @AcademicYear, @FathersDOB, @MothersDOB, 
                         @StudentBirthCertificate, @StudentAadharImg, @FathersImg, @FathersDocumentImg, 
                         @MothersImg, @MothersDocumentImg)";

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
        { "@AlternateMobile", registerStudent.AlternateMobile },
        { "@Email", registerStudent.Email },
        { "@State", registerStudent.State },
        { "@District", registerStudent.District },
        { "@Pincode", registerStudent.Pincode },
        { "@Address", registerStudent.Address },
        { "@ImagePath", uniqueFileName },
        { "@Class", registerStudent.Class },
        { "@SectionId", registerStudent.SectionId },
        { "@Caste", registerStudent.Caste },
        { "@AcademicYear", registerStudent.AcademicYear },
        { "@FathersDOB", registerStudent.FathersDOB ?? (object)DBNull.Value },
        { "@MothersDOB", registerStudent.MothersDOB ?? (object)DBNull.Value },
        { "@StudentBirthCertificate", studentBirthCertificatePath },
        { "@StudentAadharImg", studentAadharImgPath },
        { "@FathersImg", fathersImgPath },
        { "@FathersDocumentImg", fathersDocumentImgPath },
        { "@MothersImg", mothersImgPath },
        { "@MothersDocumentImg", mothersDocumentImgPath }
    };

            await _registerStudentDBH.ExecuteNonQueryAsync(query, parameters);

            return Ok(new { Message = "Student registered successfully", ImagePath = uniqueFileName });
        }

        private async Task<string> SaveFile(IFormFile file, string subFolder)
        {
            if (file == null || file.Length == 0)
                return null;

            var uploadsFolder = _env.WebRootPath ?? _env.ContentRootPath;
            uploadsFolder = Path.Combine(uploadsFolder, subFolder);

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return uniqueFileName;
        }



        [HttpGet("GetStudentByID{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            string query = @"SELECT EnrollmentNumber, StudentName, DateOfBirth, Gender, BloodGroup, FathersName, MothersName, FatherOccupation, 
                            MotherOccupation, FamilyIncome, Mobile, AlternateMobile, Email, State, District, Pincode, Address, ImagePath, 
                            Class, SectionId, Password, EnrollmentDate, Caste, AcademicYear, FathersDOB, MothersDOB, 
                            StudentBirthCertificate, StudentAadharImg, FathersImg, FathersDocumentImg, MothersImg, MothersDocumentImg 
                     FROM RegisterStudent 
                     WHERE EnrollmentNumber = @EnrollmentNumber";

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
                EnrollmentNumber = Convert.ToInt32(result["EnrollmentNumber"]),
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
                AlternateMobile = result["AlternateMobile"].ToString(),
                Email = result["Email"].ToString(),
                State = result["State"].ToString(),
                District = result["District"].ToString(),
                Pincode = result["Pincode"].ToString(),
                Address = result["Address"].ToString(),
                ImagePath = result["ImagePath"].ToString(),
                Class = result["Class"].ToString(),
                SectionId = Convert.ToInt32(result["SectionId"]),
                Password = result["Password"].ToString(),
                EnrollmentDate = Convert.ToDateTime(result["EnrollmentDate"]),
                Caste = result["Caste"].ToString(),
                AcademicYear = Convert.ToInt32(result["AcademicYear"]),
                FathersDOB = result["FathersDOB"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(result["FathersDOB"]),
                MothersDOB = result["MothersDOB"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(result["MothersDOB"]),
                StudentBirthCertificate = result["StudentBirthCertificate"].ToString(),
                StudentAadharImg = result["StudentAadharImg"].ToString(),
                FathersImg = result["FathersImg"].ToString(),
                FathersDocumentImg = result["FathersDocumentImg"].ToString(),
                MothersImg = result["MothersImg"].ToString(),
                MothersDocumentImg = result["MothersDocumentImg"].ToString()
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
        rs.AlternateMobile, 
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
        rs.SectionId, 
        rs.Caste, 
        rs.AcademicYear, 
        rs.FathersDOB, 
        rs.MothersDOB, 
        rs.StudentBirthCertificate, 
        rs.StudentAadharImg, 
        rs.FathersImg, 
        rs.FathersDocumentImg, 
        rs.MothersImg, 
        rs.MothersDocumentImg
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
                    EnrollmentNumber = Convert.ToInt32(row["EnrollmentNumber"]?.ToString()),
                    StudentName = row["StudentName"]?.ToString(),
                    DateOfBirth = row["DateOfBirth"] != DBNull.Value ? Convert.ToDateTime(row["DateOfBirth"]) : (DateTime?)null,
                    Gender = row["Gender"]?.ToString(),
                    BloodGroup = row["BloodGroup"]?.ToString(),
                    FathersName = row["FathersName"]?.ToString(),
                    MothersName = row["MothersName"]?.ToString(),
                    FatherOccupation = row["FatherOccupation"]?.ToString(),
                    MotherOccupation = row["MotherOccupation"]?.ToString(),
                    FamilyIncome = row["FamilyIncome"] != DBNull.Value ? Convert.ToDecimal(row["FamilyIncome"]) : (decimal?)null,
                    Mobile = row["Mobile"]?.ToString(),
                    AlternateMobile = row["AlternateMobile"]?.ToString(),
                    Email = row["Email"]?.ToString(),
                    State = row["State"]?.ToString(),
                    District = row["District"]?.ToString(),
                    Pincode = row["Pincode"]?.ToString(),
                    Address = row["Address"]?.ToString(),
                    ImagePath = row["ImagePath"]?.ToString(),
                    Class = row["Class"]?.ToString(),
                    Section = row["Section"]?.ToString(),
                    Password = row["Password"]?.ToString(),
                    EnrollmentDate = row["EnrollmentDate"] != DBNull.Value ? Convert.ToDateTime(row["EnrollmentDate"]) : (DateTime?)null,
                    SectionId = Convert.ToInt32(row["SectionId"]?.ToString()),
                    Caste = row["Caste"]?.ToString(),
                    AcademicYear = row["AcademicYear"] != DBNull.Value ? Convert.ToInt32(row["AcademicYear"]) : (int?)null,
                    FathersDOB = row["FathersDOB"] != DBNull.Value ? Convert.ToDateTime(row["FathersDOB"]) : (DateTime?)null,
                    MothersDOB = row["MothersDOB"] != DBNull.Value ? Convert.ToDateTime(row["MothersDOB"]) : (DateTime?)null,
                    StudentBirthCertificate = row["StudentBirthCertificate"]?.ToString(),
                    StudentAadharImg = row["StudentAadharImg"]?.ToString(),
                    FathersImg = row["FathersImg"]?.ToString(),
                    FathersDocumentImg = row["FathersDocumentImg"]?.ToString(),
                    MothersImg = row["MothersImg"]?.ToString(),
                    MothersDocumentImg = row["MothersDocumentImg"]?.ToString()
                });
            }

            return Ok(result);
        }


        [HttpDelete("DeleteStudent/{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            try
            {
                // Step 1: Delete records in StudentAttendance where EnrollmentNumber = @id
                string deleteAttendanceQuery = "DELETE FROM StudentAttendance WHERE EnrollmentNumber = @EnrollmentNumber";
                var attendanceParams = new Dictionary<string, object>
        {
            { "@EnrollmentNumber", id }
        };
                await _registerStudentDBH.ExecuteNonQueryAsync(deleteAttendanceQuery, attendanceParams);

                // Step 2: Get Student Image Paths
                string getImageQuery = "SELECT ImagePath, StudentBirthCertificate, StudentAadharImg, FathersImg, FathersDocumentImg, MothersImg, MothersDocumentImg FROM RegisterStudent WHERE EnrollmentNumber = @EnrollmentNumber";
                var getImageParams = new Dictionary<string, object>
        {
            { "@EnrollmentNumber", id }
        };

                var student = await _registerStudentDBH.ExecuteQueryAsync(getImageQuery, getImageParams);

                if (student == null || student.Rows.Count == 0)
                {
                    return NotFound(new { Message = "Student not found" });
                }

                // Step 3: Delete Student Record
                string deleteQuery = "DELETE FROM RegisterStudent WHERE EnrollmentNumber = @EnrollmentNumber";
                await _registerStudentDBH.ExecuteNonQueryAsync(deleteQuery, getImageParams);

                // Step 4: Delete Student's Images from File Storage
                var uploadsFolder = _env.WebRootPath ?? _env.ContentRootPath;

                void DeleteFile(string fileName, string subFolder)
                {
                    if (!string.IsNullOrEmpty(fileName))
                    {
                        var filePath = Path.Combine(uploadsFolder, subFolder, fileName);
                        if (System.IO.File.Exists(filePath))
                        {
                            System.IO.File.Delete(filePath);
                        }
                    }
                }

                var studentData = student.Rows[0];

                DeleteFile(studentData["ImagePath"].ToString(), "Student_images");
                DeleteFile(studentData["StudentBirthCertificate"].ToString(), "BirthCertificates");
                DeleteFile(studentData["StudentAadharImg"].ToString(), "AadharImages");
                DeleteFile(studentData["FathersImg"].ToString(), "FathersImages");
                DeleteFile(studentData["FathersDocumentImg"].ToString(), "FathersDocuments");
                DeleteFile(studentData["MothersImg"].ToString(), "MothersImages");
                DeleteFile(studentData["MothersDocumentImg"].ToString(), "MothersDocuments");

                return Ok(new { Message = "Student and all related records deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Error deleting student", Error = ex.Message });
            }
        }





        [HttpPut("EditRegisterdStudent/{id}")]
        public async Task<IActionResult> EditStudent(int id, [FromForm] RegisterStudent registerStudent)
        {
            using (var transaction = new System.Transactions.TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                try
                {
                    // Fetch existing student data
                    string getStudentQuery = "SELECT ImagePath, StudentBirthCertificate, StudentAadharImg, FathersImg, FathersDocumentImg, MothersImg, MothersDocumentImg FROM RegisterStudent WHERE EnrollmentNumber = @EnrollmentNumber";
                    var getStudentParams = new Dictionary<string, object>
            {
                { "@EnrollmentNumber", id }
            };

                    var student = await _registerStudentDBH.ExecuteQueryAsync(getStudentQuery, getStudentParams);

                    if (student == null || student.Rows.Count == 0)
                    {
                        return NotFound(new { Message = "Student not found" });
                    }

                    // Store existing file paths
                    var existingStudentData = student.Rows[0];

                    var uploadsFolder = _env.WebRootPath ?? _env.ContentRootPath;

                    // Helper function to save files and delete old ones
                    async Task<string> SaveAndReplaceFile(IFormFile newFile, string oldFileName, string folderName)
                    {
                        if (newFile == null || newFile.Length == 0) return oldFileName;

                        string folderPath = Path.Combine(uploadsFolder, folderName);
                        if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                        string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(newFile.FileName);
                        string newFilePath = Path.Combine(folderPath, uniqueFileName);

                        using (var stream = new FileStream(newFilePath, FileMode.Create))
                        {
                            await newFile.CopyToAsync(stream);
                        }

                        // Delete old file
                        if (!string.IsNullOrEmpty(oldFileName))
                        {
                            string oldFilePath = Path.Combine(folderPath, oldFileName);
                            if (System.IO.File.Exists(oldFilePath))
                            {
                                System.IO.File.Delete(oldFilePath);
                            }
                        }

                        return uniqueFileName;
                    }

                    // Upload new images and delete old ones if replaced
                    string newImagePath = await SaveAndReplaceFile(registerStudent.StudentImg, existingStudentData["ImagePath"].ToString(), "Student_images");
                    string newBirthCertificatePath = await SaveAndReplaceFile(registerStudent.StudentBirthCertificate, existingStudentData["StudentBirthCertificate"].ToString(), "BirthCertificates");
                    string newAadharPath = await SaveAndReplaceFile(registerStudent.StudentAadharImg, existingStudentData["StudentAadharImg"].ToString(), "AadharImages");
                    string newFathersImgPath = await SaveAndReplaceFile(registerStudent.FathersImg, existingStudentData["FathersImg"].ToString(), "FathersImages");
                    string newFathersDocPath = await SaveAndReplaceFile(registerStudent.FathersDocumentImg, existingStudentData["FathersDocumentImg"].ToString(), "FathersDocuments");
                    string newMothersImgPath = await SaveAndReplaceFile(registerStudent.MothersImg, existingStudentData["MothersImg"].ToString(), "MothersImages");
                    string newMothersDocPath = await SaveAndReplaceFile(registerStudent.MothersDocumentImg, existingStudentData["MothersDocumentImg"].ToString(), "MothersDocuments");

                    // Update student details
                    string updateQuery = @"
                UPDATE RegisterStudent 
                SET 
                    StudentName = @StudentName, DateOfBirth = @DateOfBirth, Gender = @Gender, BloodGroup = @BloodGroup,
                    FathersName = @FathersName, MothersName = @MothersName, FatherOccupation = @FatherOccupation, MotherOccupation = @MotherOccupation,
                    FamilyIncome = @FamilyIncome, Mobile = @Mobile, Email = @Email, State = @State, District = @District, Pincode = @Pincode,
                    Address = @Address, ImagePath = @ImagePath, Class = @Class, SectionId = @SectionId, 
                    StudentBirthCertificate = @StudentBirthCertificate, StudentAadharImg = @StudentAadharImg, 
                    FathersImg = @FathersImg, FathersDocumentImg = @FathersDocumentImg, 
                    MothersImg = @MothersImg, MothersDocumentImg = @MothersDocumentImg
                WHERE EnrollmentNumber = @EnrollmentNumber";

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
                { "@SectionId", registerStudent.SectionId },
                { "@StudentBirthCertificate", newBirthCertificatePath },
                { "@StudentAadharImg", newAadharPath },
                { "@FathersImg", newFathersImgPath },
                { "@FathersDocumentImg", newFathersDocPath },
                { "@MothersImg", newMothersImgPath },
                { "@MothersDocumentImg", newMothersDocPath }
            };

                    await _registerStudentDBH.ExecuteNonQueryAsync(updateQuery, updateParams);

                    transaction.Complete(); // Commit transaction

                    return Ok(new { Message = "Student updated successfully", ImagePath = newImagePath });
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new { Message = "Error updating student", Error = ex.Message });
                }
            }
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
        rs.SectionId,
        rs.StudentBirthCertificate, 
        rs.StudentAadharImg, 
        rs.FathersImg, 
        rs.FathersDocumentImg, 
        rs.MothersImg, 
        rs.MothersDocumentImg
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

            // Convert database values safely
            string GetString(object value) => value != DBNull.Value ? value.ToString() : string.Empty;
            DateTime? GetDateTime(object value) => value != DBNull.Value ? Convert.ToDateTime(value) : (DateTime?)null;
            decimal? GetDecimal(object value) => value != DBNull.Value ? Convert.ToDecimal(value) : (decimal?)null;
            int? GetInt(object value) => value != DBNull.Value ? Convert.ToInt32(value) : (int?)null;

            // Generate Absolute Image URLs
            string GetImageUrl(string fileName, string folder) =>
                !string.IsNullOrEmpty(fileName) ? $"{Request.Scheme}://{Request.Host}/{folder}/{fileName}" : null;

            var result = new
            {
                EnrollmentNumber = GetInt(row["EnrollmentNumber"]),
                StudentName = GetString(row["StudentName"]),
                DateOfBirth = GetDateTime(row["DateOfBirth"]),
                Gender = GetString(row["Gender"]),
                BloodGroup = GetString(row["BloodGroup"]),
                FathersName = GetString(row["FathersName"]),
                MothersName = GetString(row["MothersName"]),
                FatherOccupation = GetString(row["FatherOccupation"]),
                MotherOccupation = GetString(row["MotherOccupation"]),
                FamilyIncome = GetDecimal(row["FamilyIncome"]),
                Mobile = GetString(row["Mobile"]),
                Email = GetString(row["Email"]),
                State = GetString(row["State"]),
                District = GetString(row["District"]),
                Pincode = GetString(row["Pincode"]),
                Address = GetString(row["Address"]),
                ImagePath = GetImageUrl(GetString(row["ImagePath"]), "Student_images"),
                Class = GetString(row["Class"]),
                Section = GetString(row["Section"]),
                Password = GetString(row["Password"]),
                EnrollmentDate = GetDateTime(row["EnrollmentDate"]),
                SectionId = GetInt(row["SectionId"]),

                // Additional Documents with URLs
                StudentBirthCertificate = GetImageUrl(GetString(row["StudentBirthCertificate"]), "BirthCertificates"),
                StudentAadharImg = GetImageUrl(GetString(row["StudentAadharImg"]), "AadharImages"),
                FathersImg = GetImageUrl(GetString(row["FathersImg"]), "FathersImages"),
                FathersDocumentImg = GetImageUrl(GetString(row["FathersDocumentImg"]), "FathersDocuments"),
                MothersImg = GetImageUrl(GetString(row["MothersImg"]), "MothersImages"),
                MothersDocumentImg = GetImageUrl(GetString(row["MothersDocumentImg"]), "MothersDocuments"),
            };

            return Ok(result);
        }




        [HttpGet("GetAdmissionReceiptPdf/{enrollmentNumber}")]
        public IActionResult GetAdmissionReceiptPdf(int enrollmentNumber)
        {
            var receipt = _registerStudentDBH.GetStudentAdmissionReceipt(enrollmentNumber);
            if (receipt == null)
                return NotFound("Student not found.");

            var pdfBytes = PdfHelper.GenerateAdmissionReceiptPdf(receipt);

            return File(pdfBytes, "application/pdf", $"AdmissionReceipt_{receipt.EnrollmentNumber}.pdf");
        }



        [HttpGet("GetAllStudents")]
        public async Task<IActionResult> RegisterStudents()
        {
            string query = "SELECT EnrollmentNumber, StudentName, DateOfBirth, Gender, BloodGroup, " +
                           "FathersName, MothersName, FatherOccupation, MotherOccupation, FamilyIncome,Mobile,Email,State,District,Pincode,Address, ImagePath,Class,SectionId,AcademicYear," +
                           "StudentBirthCertificate, StudentAadharImg,FathersImg,FathersDocumentImg,MothersImg,MothersDocumentImg FROM RegisterStudent";

            var parameters = new Dictionary<string, object>();

            var StudentData = await _registerStudentDBH.ExecuteQueryAsync(query, parameters);

            if (StudentData == null || StudentData.Rows.Count == 0)
            {
                return NotFound(new { Message = "No RegisterStudents found" });
            }


            var studentsList = new List<object>();


            foreach (DataRow row in StudentData.Rows)
            {
                var students = new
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
                    FamilyIncome = row["FamilyIncome"].ToString(),
                    Mobile = row["Mobile"].ToString(),
                    Email = row["Email"].ToString(),
                    State = row["State"].ToString(),
                    District = row["District"].ToString(),
                    Pincode = row["Pincode"].ToString(),
                    Address = row["Address"].ToString(),
                    ImagePath = row["ImagePath"].ToString(),
                    Class = row["Class"].ToString(),
                    SectionId = row["SectionId"].ToString(),
                    AcademicYear = row["AcademicYear"].ToString(),
                    StudentBirthCertificate = row["StudentBirthCertificate"].ToString(),
                    StudentAadharImg = row["StudentAadharImg"].ToString(),
                    FathersImg = row["FathersImg"].ToString(),
                    FathersDocumentImg = row["FathersDocumentImg"].ToString(),
                    MothersImg = row["MothersImg"].ToString(),
                    MothersDocumentImg = row["MothersDocumentImg"].ToString(),
                };

                studentsList.Add(students);
            }

            return Ok(studentsList);
        }




    }
}
