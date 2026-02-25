using System.Collections.Generic;

namespace UploadFiles_MVC.Models
{
    public class FileUploadViewModel
    {
        public List<County> Counties { get; set; }
        public List<City> Cities { get; set; }
        public List<UploadedFileInfo> UploadedFiles { get; set; }
        public int SelectedCountyId { get; set; }
        public int SelectedCityId { get; set; }

        public FileUploadViewModel()
        {
            Counties = new List<County>();
            Cities = new List<City>();
            UploadedFiles = new List<UploadedFileInfo>();
        }
    }
}
