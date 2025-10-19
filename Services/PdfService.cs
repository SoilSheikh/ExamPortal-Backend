using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Reflection.Metadata;
using Document = iTextSharp.text.Document;

namespace ExamPortalBackend.Services
{
    public class PdfService
    {
        public byte[] GenerateReceipt(string studentName, string examTitle,decimal amount,string transactionId)
        {
            using (var ms = new MemoryStream())
            {
                Document doc = new Document(PageSize.A4);
                PdfWriter.GetInstance(doc, ms);
                doc.Open();

                var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18);
                var textFont = FontFactory.GetFont(FontFactory.HELVETICA, 12);

                doc.Add(new Paragraph("Exam Payment Receipt", titleFont));
                doc.Add(new Paragraph("\nStudent Name: "+ studentName, titleFont));
                doc.Add(new Paragraph("Exam "+ examTitle, titleFont));
                doc.Add(new Paragraph("Ammount Paid: ₹" + amount, titleFont));
                doc.Add(new Paragraph("Transaction ID:" + transactionId, titleFont));
                doc.Add(new Paragraph("\nDate:"+DateTime.Now.ToString("dd-MM-yyyy"), titleFont));

                doc.Close();
                return ms.ToArray();
            }
        }
    }
}
