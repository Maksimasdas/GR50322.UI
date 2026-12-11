using Microsoft.AspNetCore.Identity;

namespace GR50322.UI.Data
{
    public class ApplicationUser : IdentityUser
    {
        public byte[]? Avatar {  get; set; }
        //extProvider.Mappings[ext]);
    }
}
