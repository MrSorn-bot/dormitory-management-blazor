using Microsoft.AspNetCore.Identity;

namespace ProjectBlazor.Data
{
    // Add profile data for application users by adding properties to the ApplicationUser class
    public class ApplicationUser : IdentityUser
    {
        public string Prefix { get; set; }
        public string FirstName { get; set; }
        public string Lastname { get; set; }
        public int? Age { get; set; }
        public string NationalId { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }

        public bool IsActive { get; set; }

        public ICollection<RoomRental> RoomRentals { get; set; }
    }

}
