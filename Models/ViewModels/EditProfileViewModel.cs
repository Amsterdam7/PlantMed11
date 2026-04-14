using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace PlantMed.Models.ViewModels
{
    public class EditProfileViewModel
    {
        [Required, StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Profile Image")]
        public IFormFile? ProfileImage { get; set; }
    }
}
