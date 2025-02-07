using System;
using Microsoft.AspNetCore.Http;

namespace Project_sms.Data
{
    public class RegisterStudent
    {
        public string StudentName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string BloodGroup { get; set; }
        public string FathersName { get; set; }
        public string MothersName { get; set; }
        public string FatherOccupation { get; set; }
        public string MotherOccupation { get; set; }
        public string FamilyIncome { get; set; }
        public string Mobile { get; set; }
        public string AlternateMobile { get; set; }
        public string Email { get; set; }
        public string State { get; set; }
        public string District { get; set; }
        public string Pincode { get; set; }
        public string Address { get; set; }
        public IFormFile StudentImg { get; set; }
        public string Class { get; set; }
        public int SectionId { get; set; }
        public string Caste { get; set; }
        public int AcademicYear { get; set; }
        public DateTime? FathersDOB { get; set; }
        public DateTime? MothersDOB { get; set; }

        // Fix: Ensure these are IFormFile instead of string
        public IFormFile StudentBirthCertificate { get; set; }
        public IFormFile StudentAadharImg { get; set; }
        public IFormFile FathersImg { get; set; }
        public IFormFile FathersDocumentImg { get; set; }
        public IFormFile MothersImg { get; set; }
        public IFormFile MothersDocumentImg { get; set; }
    }

}
