using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace HotelGuestCheckin.Models.Entities
{
    public class User
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Required, Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required, Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;
        [Required, EmailAddress]
        public string EmailAddress { get; set; } = string.Empty;

        [Required]
        public string Username { get; set;} = string.Empty;

        [Required, DataType(DataType.Password)] //apparently for ***** type of thing
        public string Password { get; set; } = string.Empty;
    }
}
