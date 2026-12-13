using Microsoft.AspNetCore.Identity;

namespace KarmakarShopBackend.Model.Authentication
{
    public class User : IdentityUser
    {        
        [PersonalData]
        [Required(ErrorMessage = "Please, provide full name.")]
        [StringLength(maximumLength: 50, MinimumLength = 2)]
        public string FullName { get; set; }       
    }
}