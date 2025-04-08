using Microsoft.AspNetCore.Mvc;
using Project_sms.Data;
using Project_sms.DataBase_Helper;

namespace Project_sms.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdmissionFeeController : ControllerBase
    {
        private readonly FeeDBH _feeDBH;

        public AdmissionFeeController(FeeDBH feeDBH)
        {
            _feeDBH = feeDBH;
        }

        [HttpPost("SubmitAdmissionFee")]
        public IActionResult SubmitAdmissionFee([FromBody] AdmissionFeePaymentModel model)
        {
            if (model == null)
                return BadRequest("Invalid request");

            var success = _feeDBH.SubmitAdmissionFee(model, out decimal fee, out string receiptNo);

            if (!success)
                return NotFound("Fee structure not found for the given class and academic year or already paid.");

            return Ok(new
            {
                Message = "Admission fee submitted successfully.",
                AmountPaid = fee,
                ReceiptNo = receiptNo,
                EnrollmentNumber = model.EnrollmentNumber
            });
        }

        [HttpGet("GenerateAdmissionFeeReceipt/{enrollmentNumber}")]
        public IActionResult GenerateAdmissionFeeReceipt(int enrollmentNumber)
        {
            var model = _feeDBH.GetAdmissionFeeReceipt(enrollmentNumber);

            if (model == null)
                return NotFound("No admission fee record found for this enrollment number.");

            var pdfBytes = PdfHelper.GenerateAdmissionFeeReceiptPdf(model);
            return File(pdfBytes, "application/pdf", $"AdmissionFeeReceipt_{model.EnrollmentNumber}.pdf");
        }
    }
}
