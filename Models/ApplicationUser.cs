using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace FCILibararyManagementSystemReactApp.Server.Models
{
    public class ApplicationUser : IdentityUser<string>
    {

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public bool IsActive { get; set; }

        public bool IsDeleted { get; set; }

        public string State { get; set; }

        public string City { get; set; }

        public string PINCODE { get; set; }

        public string FullName { get; set; }

        public string DateOfBirth { get; set; }

        public string FullAddress { get; set; }


        [NotMapped]
        public IList<string> roles { get; set; }
    }
}
