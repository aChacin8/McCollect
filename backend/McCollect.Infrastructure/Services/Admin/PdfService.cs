using System.IO;

using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;

using McCollect.Application.Interfaces.Admin;
using McCollect.Domain.Entities.Users;

namespace McCollect.Infrastructure.Services.Admin
{
    public class PdfService : IPdfService
    {
        public byte[] GenerateUserPdf(User user)
        {
            using var memoryStream = new MemoryStream();

            using var writer = new PdfWriter(memoryStream);
            using var pdf = new PdfDocument(writer);
            using var document = new Document(pdf);

            document.Add(new Paragraph("Reporte de Usuario"));
            document.Add(new Paragraph($"Nombre: {user.FirstName} {user.LastName}"));
            document.Add(new Paragraph($"Email: {user.Email}"));
            document.Add(new Paragraph($"Estado: {user.Status}"));
            document.Add(new Paragraph($"Horario: {user.WorkStartTime} - {user.WorkEndTime}"));
            document.Add(new Paragraph($"Administrador: {(user.IsAdmin ? "Sí" : "No")}"));

            document.Close();

            return memoryStream.ToArray();
        }
    }
}
