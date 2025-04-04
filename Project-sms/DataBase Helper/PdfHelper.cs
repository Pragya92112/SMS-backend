using iTextSharp.text.pdf;
using iTextSharp.text;
using Project_sms.Data;

namespace Project_sms.DataBase_Helper
{
    public class PdfHelper
    {

       
        public static byte[] GenerateAdmissionReceiptPdf(StudentAdmissionReceipt student)
        {
            using (var stream = new MemoryStream())
            {
                Document doc = new Document(PageSize.A4, 40, 40, 60, 40);
                PdfWriter.GetInstance(doc, stream);
                doc.Open();

                // Fonts
                var schoolNameFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
                var schoolAddressFont = FontFactory.GetFont(FontFactory.HELVETICA, 12);
                var affiliationFont = FontFactory.GetFont(FontFactory.HELVETICA_OBLIQUE, 11);
                var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14);
                var labelFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
                var valueFont = FontFactory.GetFont(FontFactory.HELVETICA, 12);

                // School Details
                string schoolName = "SMS Public School";
                string schoolAddress = "123 Main Street, Noida, Uttar-Pardesh – 201318";
                string affiliationNo = "CBSE Affiliation No: 1130456";
                string receiptNo = $"SMS/{student.EnrollmentDate.Year}/{student.EnrollmentNumber}";

                // ────────────────────────────────────────────────
                // Header Table with Logo + School Info + Receipt No
                // ────────────────────────────────────────────────

                PdfPTable headerTable = new PdfPTable(2)
                {
                    WidthPercentage = 100
                };
                headerTable.SetWidths(new float[] { 20f, 80f });

                // Logo Cell
                string logoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "school_logo.png");

                if (File.Exists(logoPath))
                {
                    Image logo = Image.GetInstance(logoPath);
                    logo.ScaleToFit(80f, 80f);
                    PdfPCell logoCell = new PdfPCell(logo)
                    {
                        Border = Rectangle.NO_BORDER,
                        HorizontalAlignment = Element.ALIGN_LEFT,
                        VerticalAlignment = Element.ALIGN_TOP,
                        PaddingBottom = 10f
                    };
                    headerTable.AddCell(logoCell);
                }
                else
                {
                    PdfPCell logoCell = new PdfPCell(new Phrase("[Logo Missing]"))
                    {
                        Border = Rectangle.NO_BORDER,
                        HorizontalAlignment = Element.ALIGN_LEFT,
                        VerticalAlignment = Element.ALIGN_TOP,
                        PaddingBottom = 10f
                    };
                    headerTable.AddCell(logoCell);
                }

                // School Info + Receipt No Cell
                var schoolDetails = new Paragraph();
                schoolDetails.Add(new Phrase(schoolName + "\n", schoolNameFont));
                schoolDetails.Add(new Phrase(schoolAddress + "\n", schoolAddressFont));
                schoolDetails.Add(new Phrase(affiliationNo, affiliationFont));

                PdfPTable schoolDetailWithReceipt = new PdfPTable(2);
                schoolDetailWithReceipt.SetWidths(new float[] { 70f, 30f });
                schoolDetailWithReceipt.WidthPercentage = 100;

                PdfPCell schoolLeft = new PdfPCell(schoolDetails)
                {
                    Border = Rectangle.NO_BORDER,
                    HorizontalAlignment = Element.ALIGN_LEFT,
                    VerticalAlignment = Element.ALIGN_TOP
                };

                PdfPCell receiptCell = new PdfPCell(new Phrase($"Receipt No: {receiptNo}", labelFont))
                {
                    Border = Rectangle.NO_BORDER,
                    HorizontalAlignment = Element.ALIGN_RIGHT,
                    VerticalAlignment = Element.ALIGN_TOP,
                    PaddingTop = 5f
                };

                schoolDetailWithReceipt.AddCell(schoolLeft);
                schoolDetailWithReceipt.AddCell(receiptCell);

                PdfPCell schoolInfoCell = new PdfPCell(schoolDetailWithReceipt)
                {
                    Border = Rectangle.NO_BORDER,
                    PaddingBottom = 10f
                };

                headerTable.AddCell(schoolInfoCell);
                doc.Add(headerTable);

                // Title
                Paragraph title = new Paragraph("Student Admission Receipt", titleFont)
                {
                    Alignment = Element.ALIGN_CENTER,
                    SpacingBefore = 10f,
                    SpacingAfter = 20f
                };
                doc.Add(title);

                // ────────────────────────────────────────────────
                // STUDENT INFO TABLE
                // ────────────────────────────────────────────────

                PdfPTable table = new PdfPTable(2)
                {
                    WidthPercentage = 100
                };
                table.SetWidths(new float[] { 30f, 70f });

                void AddRow(string label, string value)
                {
                    PdfPCell labelCell = new PdfPCell(new Phrase(label, labelFont))
                    {
                        Border = Rectangle.NO_BORDER,
                        PaddingBottom = 6f
                    };
                    PdfPCell valueCell = new PdfPCell(new Phrase(value ?? "-", valueFont))
                    {
                        Border = Rectangle.NO_BORDER,
                        PaddingBottom = 6f
                    };
                    table.AddCell(labelCell);
                    table.AddCell(valueCell);
                }

                AddRow("Enrollment Number", student.EnrollmentNumber.ToString());
                AddRow("Student Name", student.StudentName);
                AddRow("Date of Birth", student.DateOfBirth.ToString("dd-MM-yyyy"));
                AddRow("Gender", student.Gender);
                AddRow("Class", student.ClassName);
                AddRow("Section", student.SectionName);
                AddRow("Mobile", student.Mobile);
                AddRow("Email", student.Email);
                AddRow("Father's Name", student.FathersName);
                AddRow("Address", student.Address);
                AddRow("Enrollment Date", student.EnrollmentDate.ToString("dd-MM-yyyy"));

                doc.Add(table);

                // ────────────────────────────────────────────────
                // FOOTER SIGNATURE SECTION
                // ────────────────────────────────────────────────

                doc.Add(new Paragraph("\n\n"));

                PdfPTable footer = new PdfPTable(2)
                {
                    WidthPercentage = 100
                };
                footer.SetWidths(new float[] { 50f, 50f });

                footer.AddCell(new PdfPCell(new Phrase("Signature of School Authority", labelFont))
                {
                    Border = Rectangle.NO_BORDER,
                    HorizontalAlignment = Element.ALIGN_LEFT,
                    PaddingTop = 30f
                });

                footer.AddCell(new PdfPCell(new Phrase("School Seal", labelFont))
                {
                    Border = Rectangle.NO_BORDER,
                    HorizontalAlignment = Element.ALIGN_RIGHT,
                    PaddingTop = 30f
                });

                doc.Add(footer);

                doc.Add(new Paragraph($"\nGenerated on: {DateTime.Now:dd MMM yyyy}", valueFont));

                doc.Close();
                return stream.ToArray();
            }
        }
    }
}