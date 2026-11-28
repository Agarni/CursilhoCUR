using System.Diagnostics;
using System.IO;

namespace MCC_CUR_NET9.Services;

public interface IPdfExportService
{
    Task ExportAndOpenAsync(byte[] pdfBytes, string fileName);
}

public class PdfExportService : IPdfExportService
{
    public async Task ExportAndOpenAsync(byte[] pdfBytes, string fileName)
    {
        var tempPath = Path.Combine(Path.GetTempPath(), fileName);
        await File.WriteAllBytesAsync(tempPath, pdfBytes);


        ProcessStartInfo psi = new()
        {
            FileName = tempPath,
            UseShellExecute = true
        };
        Process.Start(psi);

    }
}
