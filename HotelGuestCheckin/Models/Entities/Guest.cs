using System.ComponentModel.DataAnnotations;

namespace HotelGuestCheckin.Models.Entities
{
    public class Guest
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string GuestNumber{ get; set; } = Guid.NewGuid().ToString();


        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Phone]
        public string ContactNumber { get; set; } = string.Empty; //initialize empty string instead of null, also get rid of yellow squiggly lines

        [Required]

        public int RoomNumber { get; set; }


        [Range(1, 10)]
        public int NumberOfGuests { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime CheckInDateTime { get; set; } = DateTime.Now;

        [DataType(DataType.Date)]
        public DateTime ExpectedCheckOutDate { get; set; }

        public DateTime? ActualCheckOutDateTime { get; set; }

        public string Status { get; set; } = "Checked In";

        public string Notes { get; set; } = string.Empty;

    }
}
