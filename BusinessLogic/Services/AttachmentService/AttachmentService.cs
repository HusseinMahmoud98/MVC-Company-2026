using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Services.AttachmentService
{
    public class AttachmentService : IAttachmentService
    {
        private List<string> allowedExtensions = [".png", ".jpg", ".Jpeg"];

        private const int maxSize = 2_097_152; // 2 MB 

        public string? Upload(IFormFile file, string folderName)
        {
            //1. Check extension
            var extension = Path.GetExtension(file.FileName);
            if (!allowedExtensions.Contains(extension)) return null;

            //2. Check size
            if (file.Length == 0 || file.Length > maxSize) return null;

            //3. Get Located Folder
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", folderName);

            //4. Make attachment name unique -- guid
            var fileName = $"{Guid.NewGuid()}_{file.FileName}";

            //5. Get file path
            var filePath = Path.Combine(folderPath, fileName); //file location

            //6. Create file stream to copy file [unmanaged]
            using FileStream fs = new FileStream(filePath, FileMode.Create);

            //7. Use stream to copy file
            file.CopyTo(fs);

            //8. Return file name to store in Database
            return fileName;
        }

        public bool Delete(string filePath)
        {
            //1. Check if file exists
            if(!File.Exists(filePath)) return false;

            //2. Delete file
            File.Delete(filePath);
            return true;
        }
    }
}
