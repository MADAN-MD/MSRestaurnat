using Microsoft.AspNetCore.Identity;

namespace Restaurant.Services.AuthApi.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string Name { get; set; }
    }
}
