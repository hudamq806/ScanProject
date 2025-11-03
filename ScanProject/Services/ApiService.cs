using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace ScanProject.Services
{
    public class ApiService
    {
        private readonly string _baseUrl;
        private readonly HttpClient _httpClient;

        public ApiService(string baseUrl)
        {
            _baseUrl = baseUrl;
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(_baseUrl)
            };
        }

        // اختبار الاتصال بالسيرفر
        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/courses/v1.0/enum/subject-level"); // تأكد من وجود endpoint للاختبار
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        // رفع ملف
        public async Task<bool> UploadFileAsync(string endpoint, string filePath)
        {
            try
            {
                using var content = new MultipartFormDataContent();
                var fileContent = new ByteArrayContent(File.ReadAllBytes(filePath));
                fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("application/octet-stream");
                content.Add(fileContent, "file", Path.GetFileName(filePath));

                var response = await _httpClient.PostAsync(endpoint, content);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }
}
