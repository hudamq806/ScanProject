using System;
using System.IO;
using System.Threading.Tasks;

namespace ScanProject
{
    public class ScanService
    {
        private readonly TwainCore _twainCore;

        public ScanService(TwainCore twainCore)
        {
            _twainCore = twainCore ?? throw new ArgumentNullException(nameof(twainCore));
        }

        /// <summary>
        /// مسح المستند وحفظه في مجلد مؤقت
        /// </summary>
        public async Task<string> ScanDocumentAsync(IntPtr windowHandle)
        {
            if (_twainCore.CurrentSource == null)
                throw new Exception("❌ لا يوجد أجهزة ماسح ضوئي متاحة.");

            var tempDir = Path.GetTempPath();
            var fileName = $"scan_{DateTime.Now:yyyyMMdd_HHmmss}.jpg";

            var filePath = await _twainCore.ScanDocumentAsync(tempDir, fileName, windowHandle);

            if (!File.Exists(filePath))
                throw new Exception("❌ لم يتم إنشاء الملف بعد المسح.");

            return filePath;
        }
    }
}
