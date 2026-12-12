using System;
using System.IO;
using System.Web;

namespace SmartCampusSystem
{
    /// <summary>
    /// Safe handling of image uploads: extension whitelist, size limit and a
    /// check of the file's real content (magic bytes) so a script renamed to
    /// .jpg - or any non-image - is never written to disk.
    /// </summary>
    public static class UploadHelper
    {
        private const int MaxBytes = 5 * 1024 * 1024;   // 5 MB

        /// <summary>
        /// Validates and saves an uploaded image under ~/Uploads/Complaints/.
        /// Returns the app-relative URL, or null (with an error message) if rejected.
        /// The saved file name is always a fresh GUID plus a server-chosen extension.
        /// </summary>
        public static string SaveImage(HttpPostedFile file, HttpServerUtility server, out string error)
        {
            error = null;
            if (file == null || file.ContentLength == 0)
            {
                error = "Please choose an image file.";
                return null;
            }
            if (file.ContentLength > MaxBytes)
            {
                error = "Image is too large (maximum 5 MB).";
                return null;
            }

            string ext = DetectImageExtension(file);
            if (ext == null)
            {
                error = "Only JPG, PNG, GIF or WEBP images are allowed.";
                return null;
            }

            string fileName = Guid.NewGuid().ToString("N") + ext;
            string folder = server.MapPath("~/Uploads/Complaints/");
            Directory.CreateDirectory(folder);
            file.SaveAs(Path.Combine(folder, fileName));
            return "~/Uploads/Complaints/" + fileName;
        }

        /// <summary>Returns ".jpg"/".png"/".gif"/".webp" based on the file's actual bytes, or null.</summary>
        private static string DetectImageExtension(HttpPostedFile file)
        {
            byte[] head = new byte[12];
            int read;
            Stream s = file.InputStream;
            long original = s.Position;
            try
            {
                s.Position = 0;
                read = s.Read(head, 0, head.Length);
            }
            finally { s.Position = original; }

            if (read < 4) return null;

            if (head[0] == 0xFF && head[1] == 0xD8 && head[2] == 0xFF) return ".jpg";
            if (head[0] == 0x89 && head[1] == 0x50 && head[2] == 0x4E && head[3] == 0x47) return ".png";
            if (head[0] == 0x47 && head[1] == 0x49 && head[2] == 0x46 && head[3] == 0x38) return ".gif";
            if (read >= 12 && head[0] == 0x52 && head[1] == 0x49 && head[2] == 0x46 && head[3] == 0x46 &&
                head[8] == 0x57 && head[9] == 0x45 && head[10] == 0x42 && head[11] == 0x50) return ".webp";
            return null;
        }
    }
}
