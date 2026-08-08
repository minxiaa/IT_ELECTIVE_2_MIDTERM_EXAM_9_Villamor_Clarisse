using HotelGuestCheckin.Models.Entities;

namespace HotelGuestCheckin.Models.Repositories

{
    public class GuestRepository
    {
        public static List<Guest> Guests { get; set; } = new List<Guest>();
    }
}
