using Microsoft.AspNetCore.Identity;
using TechFuture.Models.UserModels;

namespace TechFuture.Data.DTO
{
    public class User : IdentityUser
    {
        public User()
        {
            
        }
        public User(UserRegisterViewModel model)
        {
            FirstName = model.FirstName;
            LastName = model.LastName;
            Email = model.Email;
            Address = model.Address;
            UserName = model.UserName;
        }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
    }
}
