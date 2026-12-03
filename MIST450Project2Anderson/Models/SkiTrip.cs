using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MIST450Project2Anderson.Models
{
    public class SkiTrip
    {
        [Key]
        public int SkiTripId { get; set; }

        [DisplayName("Trip Name")]
        public string TripName { get; set; }

        [DisplayName("Resort")]
        public string ResortName { get; set; }

        [DisplayName("Nearest City")]
        public string City { get; set; }

        [DisplayName("Trip Date")]
        public DateTime TripDate { get; set; }

        public int Guests { get; set; }
    }
}
