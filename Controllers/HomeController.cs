using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UploadFiles_MVC.Data;
using UploadFiles_MVC.Models;

namespace UploadFiles_MVC.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            var viewModel = new FileUploadViewModel
            {
                Counties = DataStore.Counties,
                Cities = new System.Collections.Generic.List<City>(),
                UploadedFiles = DataStore.UploadedFiles
            };

            return View(viewModel);
        }

        public JsonResult GetCities(int countyId)
        {
            var cities = DataStore.Cities
                .Where(c => c.CountyId == countyId)
                .Select(c => new { c.Id, c.Name })
                .ToList();

            return Json(cities, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult Upload(HttpPostedFileBase file, int countyId, int cityId)
        {
            if (file == null || file.ContentLength == 0)
            {
                return Json(new { success = false, message = "Please select a file to upload." });
            }

            var county = DataStore.Counties.FirstOrDefault(c => c.Id == countyId);
            var city = DataStore.Cities.FirstOrDefault(c => c.Id == cityId);

            if (county == null || city == null)
            {
                return Json(new { success = false, message = "Please select a valid County and City." });
            }

            string uploadsPath = Server.MapPath("~/App_Data/Uploads");
            if (!Directory.Exists(uploadsPath))
            {
                Directory.CreateDirectory(uploadsPath);
            }

            string uniqueFileName = Guid.NewGuid().ToString("N") + "_" + Path.GetFileName(file.FileName);
            string filePath = Path.Combine(uploadsPath, uniqueFileName);
            file.SaveAs(filePath);

            var uploadedFile = new UploadedFileInfo
            {
                FileName = file.FileName,
                FileSize = file.ContentLength,
                County = county.Name,
                City = city.Name,
                UploadDate = DateTime.Now
            };

            DataStore.UploadedFiles.Add(uploadedFile);

            return Json(new
            {
                success = true,
                message = "File uploaded successfully.",
                fileInfo = new
                {
                    uploadedFile.FileName,
                    uploadedFile.FileSize,
                    uploadedFile.County,
                    uploadedFile.City,
                    UploadDate = uploadedFile.UploadDate.ToString("MM/dd/yyyy hh:mm tt")
                }
            });
        }
    }
}
