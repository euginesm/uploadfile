using System.Collections.Generic;
using UploadFiles_MVC.Models;

namespace UploadFiles_MVC.Data
{
    public static class DataStore
    {
        public static List<County> Counties { get; } = new List<County>
        {
            new County { Id = 1, Name = "Los Angeles County" },
            new County { Id = 2, Name = "Cook County" },
            new County { Id = 3, Name = "Harris County" },
            new County { Id = 4, Name = "Maricopa County" }
        };

        public static List<City> Cities { get; } = new List<City>
        {
            // Los Angeles County
            new City { Id = 1, Name = "Los Angeles", CountyId = 1 },
            new City { Id = 2, Name = "Long Beach", CountyId = 1 },
            new City { Id = 3, Name = "Santa Monica", CountyId = 1 },
            new City { Id = 4, Name = "Pasadena", CountyId = 1 },

            // Cook County
            new City { Id = 5, Name = "Chicago", CountyId = 2 },
            new City { Id = 6, Name = "Evanston", CountyId = 2 },
            new City { Id = 7, Name = "Oak Park", CountyId = 2 },
            new City { Id = 8, Name = "Cicero", CountyId = 2 },

            // Harris County
            new City { Id = 9, Name = "Houston", CountyId = 3 },
            new City { Id = 10, Name = "Pasadena", CountyId = 3 },
            new City { Id = 11, Name = "Baytown", CountyId = 3 },
            new City { Id = 12, Name = "Katy", CountyId = 3 },

            // Maricopa County
            new City { Id = 13, Name = "Phoenix", CountyId = 4 },
            new City { Id = 14, Name = "Scottsdale", CountyId = 4 },
            new City { Id = 15, Name = "Tempe", CountyId = 4 },
            new City { Id = 16, Name = "Mesa", CountyId = 4 }
        };

        public static List<UploadedFileInfo> UploadedFiles { get; } = new List<UploadedFileInfo>();
    }
}
