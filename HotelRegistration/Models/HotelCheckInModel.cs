using System.ComponentModel.DataAnnotations;

namespace HotelRegistration.Models
{
    public class HotelCheckInModel
    {
        [Key]
        public int CheckInId { get; set; }

        [Required]
        public string GuestName { get; set; }

        [Required]
        public string RoomNumber { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime CheckInDate { get; set; }

        [Required]
        [Range(1, 30, ErrorMessage = "Number of nights must be between 1 and 30")]
        public int NumberOfNights { get; set; }

        [Phone]
        public string ContactNumber { get; set; }

        [EmailAddress]
        public string Email { get; set; }
    }
}
