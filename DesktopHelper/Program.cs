using ScanProject;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var twainCore = new TwainCore();
var scanService = new ScanService(twainCore);

app.MapPost("/scan", async (HttpContext context) =>
{
    try
    {
        string scannedFile = await scanService.ScanDocumentAsync(IntPtr.Zero);

        byte[] fileBytes = await System.IO.File.ReadAllBytesAsync(scannedFile);
        string base64File = Convert.ToBase64String(fileBytes);

        return Results.Json(new
        {
            success = true,
            fileBase64 = base64File,
            fileName = System.IO.Path.GetFileName(scannedFile)
        });
    }
    catch (Exception ex)
    {
        return Results.Json(new { success = false, message = $"حدث خطأ أثناء المسح: {ex.Message}" });
    }
});

app.Run("http://localhost:5001"); // DesktopHelper يستمع على هذا البورت
