using iTextSharp.text;
using iTextSharp.text.pdf;
using QRCoder;
using System;
using System.IO;
using Project_sms.Data;

// Optional alias
using PdfImage = iTextSharp.text.Image;

namespace Project_sms.DataBase_Helper
{
    public class PdfHelper
    {
        public static byte[] GenerateAdmissionReceiptPdf(StudentAdmissionReceipt student)
        {
            using (var stream = new MemoryStream())
            {
                Document doc = new Document(PageSize.A4, 40, 40, 40, 40);
                PdfWriter.GetInstance(doc, stream);
                doc.Open();

                // Fonts
                var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14);
                var subHeaderFont = FontFactory.GetFont(FontFactory.HELVETICA, 12);
                var labelFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11);
                var valueFont = FontFactory.GetFont(FontFactory.HELVETICA, 11);

                string schoolName = "SMS Public School";
                string schoolAddress = "123 Main Street, Noida, Uttar Pradesh – 201318";
                string affiliationNo = "CBSE Affiliation No: 1130456";
                string receiptNo = $"SMS/{student.EnrollmentDate.Year}/{student.EnrollmentNumber}";
                string qrContent = $"{receiptNo} - {student.StudentName}";

                // Header with Logo - School Info - QR Code
                PdfPTable headerTable = new PdfPTable(3) { WidthPercentage = 100 };
                headerTable.SetWidths(new float[] { 20f, 60f, 20f });

                string logoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "school_logo.png");
                if (File.Exists(logoPath))
                {
                    PdfImage logo = PdfImage.GetInstance(logoPath);
                    logo.ScaleToFit(60f, 60f);
                    headerTable.AddCell(new PdfPCell(logo)
                    {
                        Border = Rectangle.NO_BORDER,
                        HorizontalAlignment = Element.ALIGN_LEFT
                    });
                }
                else
                {
                    headerTable.AddCell(new PdfPCell(new Phrase("[Logo]"))
                    {
                        Border = Rectangle.NO_BORDER,
                        HorizontalAlignment = Element.ALIGN_LEFT
                    });
                }

                var schoolDetails = new Paragraph();
                schoolDetails.Add(new Phrase(schoolName + "\n", headerFont));
                schoolDetails.Add(new Phrase(schoolAddress + "\n", subHeaderFont));
                schoolDetails.Add(new Phrase(affiliationNo, subHeaderFont));

                headerTable.AddCell(new PdfPCell(schoolDetails)
                {
                    Border = Rectangle.NO_BORDER,
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    VerticalAlignment = Element.ALIGN_MIDDLE
                });

                using (QRCodeGenerator qrGen = new QRCodeGenerator())
                {
                    QRCodeData qrData = qrGen.CreateQrCode(qrContent, QRCodeGenerator.ECCLevel.Q);
                    PngByteQRCode qrCode = new PngByteQRCode(qrData);
                    byte[] qrBytes = qrCode.GetGraphic(20);

                    PdfImage qrImage = PdfImage.GetInstance(qrBytes);
                    qrImage.ScaleAbsolute(60f, 60f);

                    headerTable.AddCell(new PdfPCell(qrImage)
                    {
                        Border = Rectangle.NO_BORDER,
                        HorizontalAlignment = Element.ALIGN_RIGHT
                    });
                }

                doc.Add(headerTable);

                // Title
                doc.Add(new Paragraph("\nStudent Admission Receipt", headerFont)
                {
                    Alignment = Element.ALIGN_CENTER,
                    SpacingAfter = 15f
                });

                // Info Table
                PdfPTable infoTable = new PdfPTable(2) { WidthPercentage = 100 };
                infoTable.SetWidths(new float[] { 30f, 70f });

                void AddRow(string label, string value)
                {
                    infoTable.AddCell(new PdfPCell(new Phrase(label, labelFont)) { Border = Rectangle.NO_BORDER, PaddingBottom = 5f });
                    infoTable.AddCell(new PdfPCell(new Phrase(value ?? "-", valueFont)) { Border = Rectangle.NO_BORDER, PaddingBottom = 5f });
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

                doc.Add(infoTable);

                // Footer
                doc.Add(new Paragraph("\n\n"));

                PdfPTable footerTable = new PdfPTable(2) { WidthPercentage = 100 };
                footerTable.SetWidths(new float[] { 50f, 50f });

                footerTable.AddCell(new PdfPCell(new Phrase("Signature of School Authority", labelFont))
                {
                    Border = Rectangle.NO_BORDER,
                    HorizontalAlignment = Element.ALIGN_LEFT,
                    PaddingTop = 30f
                });
                footerTable.AddCell(new PdfPCell(new Phrase("School Seal", labelFont))
                {
                    Border = Rectangle.NO_BORDER,
                    HorizontalAlignment = Element.ALIGN_RIGHT,
                    PaddingTop = 30f
                });

                doc.Add(footerTable);
                doc.Add(new Paragraph($"\nGenerated on: {DateTime.Now:dd MMM yyyy}", valueFont));

                doc.Close();
                return stream.ToArray();
            }
        }

        public static byte[] GenerateAdmissionFeeReceiptPdf(AdmissionFeeReceiptModel model)
        {
            using var stream = new MemoryStream();
            var doc = new Document(PageSize.A4, 40, 40, 60, 40);
            PdfWriter.GetInstance(doc, stream);
            doc.Open();

            var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
            var labelFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
            var valueFont = FontFactory.GetFont(FontFactory.HELVETICA, 12);

            var schoolName = "SMS Public School";
            var schoolAddress = "123 Main Street, Noida, UP – 201318";
            var affiliationNo = "CBSE Affiliation No: 1130456";

            doc.Add(new Paragraph(schoolName, titleFont) { Alignment = Element.ALIGN_CENTER });
            doc.Add(new Paragraph(schoolAddress, valueFont) { Alignment = Element.ALIGN_CENTER });
            doc.Add(new Paragraph(affiliationNo, valueFont) { Alignment = Element.ALIGN_CENTER });
            doc.Add(new Paragraph("\n"));

            doc.Add(new Paragraph("Admission Fee Receipt", titleFont) { Alignment = Element.ALIGN_CENTER });
            doc.Add(new Paragraph("\n"));

            var table = new PdfPTable(2) { WidthPercentage = 100 };
            table.DefaultCell.Border = Rectangle.NO_BORDER;

            void AddRow(string label, string value)
            {
                table.AddCell(new Phrase(label, labelFont));
                table.AddCell(new Phrase(value ?? "-", valueFont));
            }

            AddRow("Receipt No", model.ReceiptNo);
            AddRow("Enrollment Number", model.EnrollmentNumber.ToString());
            AddRow("Student Name", model.StudentName);
            AddRow("Class", model.ClassName);
            AddRow("Section", model.SectionName);
            AddRow("Amount Paid", model.AmountPaid.ToString("C"));
            AddRow("Payment Date", model.PaymentDate.ToString("dd-MM-yyyy"));

            doc.Add(table);

            doc.Add(new Paragraph("\n\n"));
            doc.Add(new Paragraph("Signature of School Authority", labelFont) { Alignment = Element.ALIGN_RIGHT });

            doc.Close();
            return stream.ToArray();
        }




        public static byte[] GenerateMonthlyFeeReceiptPdf(MonthlyFeeReceiptDto model)
        {
            using var stream = new MemoryStream();
            var doc = new Document(PageSize.A4, 40, 40, 60, 40);
            PdfWriter.GetInstance(doc, stream);
            doc.Open();

            var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
            var labelFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
            var valueFont = FontFactory.GetFont(FontFactory.HELVETICA, 12);

            var schoolName = "SMS Public School";
            var schoolAddress = "123 Main Street, Noida, UP – 201318";
            var affiliationNo = "CBSE Affiliation No: 1130456";

            doc.Add(new Paragraph(schoolName, titleFont) { Alignment = Element.ALIGN_CENTER });
            doc.Add(new Paragraph(schoolAddress, valueFont) { Alignment = Element.ALIGN_CENTER });
            doc.Add(new Paragraph(affiliationNo, valueFont) { Alignment = Element.ALIGN_CENTER });
            doc.Add(new Paragraph("\n"));

            doc.Add(new Paragraph("Monthly Fee Receipt", titleFont) { Alignment = Element.ALIGN_CENTER });
            doc.Add(new Paragraph("\n"));

            PdfPTable table = new PdfPTable(2) { WidthPercentage = 100 };
            table.DefaultCell.Border = Rectangle.NO_BORDER;

            void AddRow(string label, string value)
            {
                table.AddCell(new Phrase(label, labelFont));
                table.AddCell(new Phrase(value ?? "-", valueFont));
            }

            var current = model.CurrentPayment;
            var previous = model.PreviousPayment;

            AddRow("Receipt No", current.ReceiptNo);
            AddRow("Enrollment Number", current.EnrollmentNumber.ToString());
            AddRow("Month", $"{current.MonthName} {current.Year}");
            AddRow("Amount Paid", current.AmountPaid.ToString("C"));
            AddRow("Late Fee", current.LateFee.ToString("C"));
            AddRow("Discount", current.Discount.ToString("C"));
            AddRow("Payment Date", current.PaymentDate.ToString("dd-MM-yyyy"));

            doc.Add(table);
            doc.Add(new Paragraph("\n"));

            if (previous != null)
            {
                doc.Add(new Paragraph("Previous Month Payment Summary", labelFont));
                PdfPTable prevTable = new PdfPTable(2) { WidthPercentage = 100 };
                prevTable.DefaultCell.Border = Rectangle.NO_BORDER;

                void AddPrevRow(string label, string value)
                {
                    prevTable.AddCell(new Phrase(label, labelFont));
                    prevTable.AddCell(new Phrase(value ?? "-", valueFont));
                }

                AddPrevRow("Month", $"{previous.MonthName} {previous.Year}");
                AddPrevRow("Receipt No", previous.ReceiptNo);
                AddPrevRow("Amount Paid", previous.AmountPaid.ToString("C"));
                AddPrevRow("Payment Date", previous.PaymentDate.ToString("dd-MM-yyyy"));

                doc.Add(prevTable);
                doc.Add(new Paragraph("\n"));
            }

            doc.Add(new Paragraph("Signature of School Authority", labelFont) { Alignment = Element.ALIGN_RIGHT });

            doc.Close();
            return stream.ToArray();
        }

    }
}
