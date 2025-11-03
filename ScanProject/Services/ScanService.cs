using System;
using System.IO;
using System.Threading.Tasks;

namespace ScanProject.Services
{
    public class ScanService
    {
        // إذا كنت تستخدم TwainCore، يمكن إضافة كائنه هنا. الآن سنستخدم محاكاة.
        public ScanService()
        {
            // لا شيء حقيقي الآن
        }

        // محاكاة الاستماع لطلبات API
        public async Task StartListening()
        {
            while (true)
            {
                Console.WriteLine("في انتظار طلب المسح من API...");
                await Task.Delay(5000); // تحقق كل 5 ثواني

                // محاكاة إنشاء ملف مسح ضوئي
                string tempPath = Path.Combine(Path.GetTempPath(), "scan_test.jpg");
                if (!File.Exists(tempPath))
                {
                    using (var bmp = new System.Drawing.Bitmap(200, 200))
                    using (var g = System.Drawing.Graphics.FromImage(bmp))
                    {
                        g.Clear(System.Drawing.Color.LightGray);
                        bmp.Save(tempPath, System.Drawing.Imaging.ImageFormat.Jpeg);
                    }
                }

                Console.WriteLine($"تم المسح (محاكاة): {tempPath}");

                // هنا يمكنك رفع الملف إلى API البعيد
            }
        }
    }
}


//public class ScanService
//{
//    private readonly TwainCore _twainCore;

//    //public ScanService(TwainCore twainCore)
//    //{
//    //    _twainCore = twainCore ?? throw new ArgumentNullException(nameof(twainCore));
//    //}
//    public ScanService(TwainCore? twainCore = null)
//    {
//        _twainCore = twainCore ?? new TwainCore();
//    }

//    /// <summary>
//    /// دالة وهمية للاستماع للطلبات
//    /// هنا يمكنك وضع الكود الذي ينتظر طلب المسح من API البعيد
//    /// </summary>
//    public async Task StartListening()
//    {
//        while (true)
//        {
//            try
//            {
//                // مثال: تحقق من وجود طلب مسح
//                bool requestExists = await CheckForScanRequestAsync();
//                if (requestExists)
//                {
//                    string file = await _twainCore.ScanDocumentAsync(
//                        Path.GetTempPath(),
//                        $"scan_{DateTime.Now:yyyyMMdd_HHmmss}.jpg",
//                        IntPtr.Zero
//                    );

//                    // مثال: رفع الملف إلى API بعيد
//                    await UploadFileToApiAsync(file);
//                }

//                await Task.Delay(2000); // الانتظار 2 ثانية قبل التحقق مرة أخرى
//            }
//            catch (Exception ex)
//            {
//                // يمكنك تسجيل الخطأ أو تجاهله
//                Console.WriteLine(ex.Message);
//            }
//        }
//    }

//    private Task<bool> CheckForScanRequestAsync()
//    {
//        // هنا ضع الكود الفعلي للتحقق من وجود طلب مسح من API البعيد
//        return Task.FromResult(true);
//    }

//    private Task UploadFileToApiAsync(string filePath)
//    {
//        // هنا ضع كود رفع الملف إلى API البعيد
//        Console.WriteLine("تم المسح ورفع الملف: " + filePath);
//        return Task.CompletedTask;
//    }
//}
