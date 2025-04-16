using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeeController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly MonthlyFeeDBH _dbHelper;

        public FeeController(IConfiguration configuration)
        {
            _configuration = configuration;
            string connectionString = _configuration.GetConnectionString("DefaultConnection");
            _dbHelper = new MonthlyFeeDBH(connectionString);
        }

        [HttpPost("SaveMonthlyFeePayment")]
        public IActionResult SaveMonthlyFeePayment([FromBody] MonthlyFeePaymentDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid request data.");

            var fee = new FeeLedger
            {
                EnrollmentNumber = dto.EnrollmentNumber,
                AcademicYearId = dto.AcademicYearId,
                ClassId = dto.ClassId,
                MonthName = dto.MonthName,
                Year = dto.Year,
                MonthlyFee = dto.MonthlyFee,
                LateFee = dto.LateFee,
                Discount = dto.Discount,
                AmountPaid = dto.AmountPaid,
                ReceiptNo = dto.ReceiptNo,
                PaymentDate = DateTime.Now,
                IsAdmissionFee = false
            };

            bool isSaved = _dbHelper.SaveMonthlyFee(fee);

            if (isSaved)
                return Ok(new { message = "Monthly fee recorded successfully." });
            else
                return StatusCode(500, "Failed to save monthly fee record.");
        }



        [HttpGet("GetMonthlyFeeByEnrollment/{enrollmentNumber}")]
        public IActionResult GetMonthlyFeeByEnrollment(int enrollmentNumber)
        {
            var fees = _dbHelper.GetMonthlyFeeByEnrollment(enrollmentNumber);
            if (fees == null || fees.Count == 0)
                return NotFound("No records found.");

            return Ok(fees);
        }


        [HttpGet("GetMonthlyFeeFiltered")]
        public IActionResult GetMonthlyFeeFiltered(
    int enrollmentNumber,
    string? month = null,
    int? year = null,
    DateTime? startDate = null,
    DateTime? endDate = null)
        {
            var fees = _dbHelper.GetMonthlyFeeFiltered(enrollmentNumber, month, year, startDate, endDate);

            if (fees == null || fees.Count == 0)
                return NotFound("No records found for given criteria.");

            return Ok(fees);
        }


        [HttpGet("GenerateMonthlyFeeReceipt/{feeId}")]
        public IActionResult GenerateMonthlyFeeReceipt(int feeId)
        {
            var currentPayment = _dbHelper.GetFeeById(feeId);
            if (currentPayment == null)
                return NotFound("Current payment not found.");

            var previousPayment = _dbHelper.GetPreviousMonthPayment(currentPayment.EnrollmentNumber, currentPayment.MonthName, currentPayment.Year);

            MonthlyFeeReceiptDto receiptData = new()
            {
                CurrentPayment = currentPayment,
                PreviousPayment = previousPayment
            };

            byte[] pdfBytes = PdfHelper.GenerateMonthlyFeeReceiptPdf(receiptData); // You already have PDF logic?

            return File(pdfBytes, "application/pdf", $"FeeReceipt_{currentPayment.EnrollmentNumber}_{currentPayment.MonthName}{currentPayment.Year}.pdf");
        }


    }
}

