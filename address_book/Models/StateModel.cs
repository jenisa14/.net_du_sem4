using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace address_book.Models
{
    public class StateModel
    {
        public int? StateID { get; set; }

        [Required]
        public string StateName { get; set; }

        //[Required]
        //[DisplayName("State Name")]
        //public int CountryID { get; set; }
       

        [Required]
        [DisplayName("State Code")]
        public string StateCode { get; set; }
    }
}
