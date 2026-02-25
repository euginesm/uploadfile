using System;

namespace UploadFiles_MVC.Models
{
    public class UploadedFileInfo
    {
        public string FileName { get; set; }
        public long FileSize { get; set; }
        public string County { get; set; }
        public string City { get; set; }
        public DateTime UploadDate { get; set; }
    }
}
