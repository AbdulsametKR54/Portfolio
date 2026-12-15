using Microsoft.AspNetCore.Http;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using System.Threading.Tasks;
using System.Linq;

namespace Portfolio.Helpers
{
    public class FileUploadHelper
    {
        private const long MaxFileSize = 5 * 1024 * 1024;

        private static readonly string[] AllowedExtensions =
        {
            ".jpg",
            ".jpeg",
            ".png",
            ".webp"
        };

        /// <summary>
        ///  Bu metot, dosya yükleme işlemlerini doğrulamak için yardımcı bir metottur.
        ///  Dosya boyutu ve uzantısı gibi kriterleri kontrol eder.
        ///  Maksimum dosya boyutu 5 MB olarak belirlenmiştir ve yalnızca .jpg, .jpeg, .png ve .webp uzantılı dosyalar kabul edilir.
        /// </summary>
        /// param name="file">Doğrulanacak dosya.</param>
        /// returns>Dosya geçerliyse true, aksi takdirde false döner.</returns>
        public static bool ValidateFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return false;

            if (file.Length > MaxFileSize)
                return false;

            string extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!AllowedExtensions.Contains(extension))
                return false;

            return true;
        }

        /// <summary>
        ///  Bu metot, dosya yükleme işlemleri için benzersiz bir dosya adı oluşturur.
        /// </summary>
        /// <param name="file">Benzersiz dosya adı oluşturulacak dosya.</param>
        /// <returns>Benzersiz dosya adı.</returns>
        public static string GenerateUniqueFileName(IFormFile file)
        {
            string extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            return $"{Guid.NewGuid()}{extension}";
        }

        /// <summary>
        /// Bu metot, dosyayı belirtilen klasöre kaydeder ve dosyanın web yolunu döner.
        /// </summary>
        /// <param name="file"></param>
        /// <param name="environment"></param>
        /// <param name="folder"></param>
        /// <returns></returns>
        public static async Task<string?> SaveFileAsync(IFormFile file,
        IWebHostEnvironment environment,
        string folder)
        {
            if (!ValidateFile(file))
                return null;

            if (!await ValidateFileContentAsync(file))
                return null;
            
            if (folder != "project" && folder != "herosection")
                return null;

            string fileName = GenerateUniqueFileName(file);

            string directory = Path.Combine(
                environment.WebRootPath,
                "images",
                folder
            );

            Directory.CreateDirectory(directory);

            string filePath = Path.Combine(directory, fileName);

            using (var stream = new FileStream(filePath, FileMode.CreateNew))
            {
                await file.CopyToAsync(stream);
            }

            return $"/images/{folder}/{fileName}";
        }

        /// <summary>
        /// Bu metot, dosyanın içeriğini doğrulamak için kullanılır. Dosyanın başındaki belirli baytları kontrol ederek dosya türünü belirler.
        /// </summary>
        /// <param name="file">Doğrulanacak dosya.</param>
        /// <returns>Dosya geçerliyse true, aksi takdirde false döner.</returns>
        private static async Task<bool> ValidateFileContentAsync(IFormFile file)
        {
            byte[] buffer = new byte[12];

            using var stream = file.OpenReadStream();

            int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);

            if (bytesRead < 12)
                return false;

            string extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            // JPEG
            if (extension == ".jpg" || extension == ".jpeg")
            {
                return buffer[0] == 0xFF &&
                       buffer[1] == 0xD8 &&
                       buffer[2] == 0xFF;
            }

            // PNG
            if (extension == ".png")
            {
                return buffer.Take(8).SequenceEqual(new byte[]
                {
                    0x89, 0x50, 0x4E, 0x47,
                    0x0D, 0x0A, 0x1A, 0x0A
                });
            }

            // WEBP
            if (extension == ".webp")
            {
                return System.Text.Encoding.ASCII.GetString(buffer, 0, 4) == "RIFF" &&
                       System.Text.Encoding.ASCII.GetString(buffer, 8, 4) == "WEBP";
            }

            return false;
        }
    }
}
