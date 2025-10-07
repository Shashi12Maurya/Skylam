
namespace ERP.Domain.Entities
{
    public class LoginModel
    {
        public int statuscode { get; set; }
        public string message { get; set; }
        public string auth { get; set; }
        public UserDetails oUserDetails { get; set; }
        public ViewUserDetails oViewUserDetails { get; set; }
        public int RequireIPValidation { get; set; }
    }

}
