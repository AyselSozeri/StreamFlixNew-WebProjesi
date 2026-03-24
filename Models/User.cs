
namespace StreamFlix.Models
{
    public class User
    {
        public int Id { get; set; } // isteğe bağlı
        public string Email { get; set; }
        public string Password { get; set; }
        public string Name { get; set; }

        public string? ProfilePictureUrl { get; set; } // Profil resmi (opsiyonel)

        public string? Bio { get; set; }               // Kısa biyografi

        
    }
}
