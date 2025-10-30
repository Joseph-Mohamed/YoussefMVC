using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BusinessLogic.Services.AttachmentService
{
    public class AttachmentService : IAttachmentService
    {
        List<string> allowedExtensions = [".png", ".jpg", ".jpeg"];
        //2MB==> Bytes ==> 2 * 1024 * 1024 bytes
        const int maxSize = 2_097_152;
        public string? Upload(IFormFile file, string folderName)
        {
            //1- checkExtension
            var extension = Path.GetExtension(file.FileName);//Mariam.png==>.png
            if (!allowedExtensions.Contains(extension)) return null;
            //2- checkSize
            if (file.Length > maxSize || file.Length == 0) return null;
            //3- Get located path
            //var folderPath = $"{Directory.GetCurrentDirectory()}\\wwwroot\\files\\{folderName}";
           var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\files", folderName);
            //4- Make Attachment Name Unique
            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            //5- Get file path
            var filePath = Path.Combine(folderPath, fileName);
            //6-Create file stream
            using  FileStream fs = new FileStream(filePath, FileMode.Create);
            /*
             FileMode.CreateNew ==> Creates a new file. An exception(IOE) is thrown if the file already exists.
                FileMode.Create ==> Creates a new file. If the file already exists, it will be overwritten.
                FileMode.Open ==> Opens an existing file. An exception is thrown if the file does not exist.
            FileMode.Append ==> Opens the file if it exists or creates a new file if not exist .Data is written to the end of the file.
            FileMode.Truncate ==> Opens an existing file and clears its contents.(length = 0)
            FileMode.OpenOrCreate ==> Opens the file if it exists or creates a new file if not exist.
             */

            //7-use file stream to copy file
            file.CopyTo(fs);
            //8-return filename to store in db
            return fileName;
        }
        public bool Delete(string filePath)
        {
            if(File.Exists(filePath))
            {
                File.Delete(filePath);
                return true;
            }
            return false;
        }

        
    }
}
