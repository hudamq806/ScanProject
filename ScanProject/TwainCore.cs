using NTwain;
using NTwain.Data;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Threading.Tasks;

namespace ScanProject
{
    public class TwainCore
    {
        private readonly TwainSession _twainSession;
        private string _tempPath;

        public event EventHandler<StateChangedArgs> StateChanged;
        public int State { get; private set; }
        public DataSource CurrentSource => _twainSession.CurrentSource;

        public TwainCore()
        {
            var appId = TWIdentity.CreateFromAssembly(
                DataGroups.Image | DataGroups.Audio,
                System.Reflection.Assembly.GetExecutingAssembly());

            _twainSession = new TwainSession(appId);

            // الاشتراك بالأحداث
            _twainSession.TransferReady += _twainSession_TransferReady;
            _twainSession.StateChanged += _twainSession_StateChanged;

            // محاولة فتح الجلسة
            var rc = _twainSession.Open();
            if (rc != ReturnCode.Success)
            {
                throw new InvalidProgramException("❌ حدث خطأ أثناء فتح جلسة الماسح الضوئي.");
            }

        }

        private void _twainSession_TransferReady(object sender, TransferReadyEventArgs e)
        {
            if (_twainSession.CurrentSource == null) return;

            // حفظ الملف مؤقت بصيغة TIFF
            var fileSetup = new TWSetupFileXfer
            {
                Format = FileFormat.Tiff,
                FileName = Path.Combine(Path.GetTempPath(), $"scan_temp_{DateTime.Now:yyyyMMdd_HHmmss}.tif")
            };

            _tempPath = fileSetup.FileName;
            _twainSession.CurrentSource.DGControl.SetupFileXfer.Set(fileSetup);
        }

        private void _twainSession_StateChanged(object sender, EventArgs e)
        {
            State = _twainSession.State;
            StateChanged?.Invoke(this, new StateChangedArgs { NewState = State });
        }

        public async Task<string> ScanDocumentAsync(string directory, string fileName, IntPtr windowHandle)
        {
            var tcs = new TaskCompletionSource<string>();

            EventHandler<DataTransferredEventArgs> eventHandler = null;
            eventHandler = (s, e) =>
            {
                _twainSession.DataTransferred -= eventHandler;

                try
                {
                    string finalPath = Path.Combine(directory, fileName);
                    using (var img = Image.FromFile(_tempPath))
                    {
                        img.Save(finalPath, ImageFormat.Jpeg);
                    }
                    if (File.Exists(_tempPath)) File.Delete(_tempPath);
                    tcs.TrySetResult(finalPath);
                }
                catch (Exception ex)
                {
                    tcs.TrySetException(new Exception("❌ حدث خطأ أثناء حفظ الملف النهائي: " + ex.Message));
                }
            };

            _twainSession.DataTransferred += eventHandler;

            _twainSession.TransferError += (s, e) =>
            {
                tcs.TrySetException(new Exception("❌ حدث خطأ أثناء المسح الضوئي."));
            };

            if (_twainSession.State == 4)
                _twainSession.CurrentSource.Enable(SourceEnableMode.NoUI, false, windowHandle);

            return await tcs.Task;
        }
    }

    public class StateChangedArgs : EventArgs
    {
        public int NewState { get; set; }
    }
}
