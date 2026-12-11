using System.ComponentModel.DataAnnotations;

namespace URL_Shortener.DTO
{
    public class RegisterUserDTO
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string CaptchaToken { get; set; } = string.Empty;
    }
}
