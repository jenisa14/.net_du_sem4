using System.ComponentModel.DataAnnotations;

namespace address_book.Models
{
    public class DashboardModel
    {
        public int CityCount { get; set; }
        public int StateCount { get; set; }
        public int CountryCount { get; set; }
        //public int DashboardCount { get; set; }
    }
}


