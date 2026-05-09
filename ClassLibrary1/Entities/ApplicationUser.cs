namespace Ecommerce.Core.Entities
{
    public class ApplicationUser
    {
        public int id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string passwordSalt { get; set; }
        public string Role { get; set; }
        public string? RefreshToken { get; set; }

        public DateTime? RefreshTokenExpiryTime { get; set; }

        public DateTime CreatedAt { get; set; }






    }
       
}
