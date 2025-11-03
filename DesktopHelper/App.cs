using ScanProject.Services;
using System;
using System.Threading.Tasks;
using System.Windows;

namespace DesktopHelper
{
    public partial class App : Application
    {
        private ScanService _scanService;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                // إنشاء ScanService
                _scanService = new ScanService();

                // بدء الاستماع لطلبات API البعيد
                Task.Run(() => _scanService.StartListening());

                // التطبيق سيبقى يعمل في الخلفية بدون نافذة
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ حدث خطأ أثناء بدء DesktopHelper: " + ex.Message);
                Shutdown();
            }
        }
    }
}
