using System.ComponentModel.DataAnnotations;

namespace InfraStructure.ViewModels
{
    public class TeamMemberVm
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = "Manager";
        public string TemporaryPassword { get; set; } = string.Empty;
        public bool MustChangePassword { get; set; } = true;
        public bool Active { get; set; } = true;
    }

    public class TeamMemberCreateVm
    {
        public int Id { get; set; }

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [RegularExpression(@"^[^@\s]+@royalyork\.com$", ErrorMessage = "Staff accounts must use a @royalyork.com email.")]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = "Manager";

        [Required]
        [MinLength(8, ErrorMessage = "Initial password must be at least 8 characters.")]
        public string InitialPassword { get; set; } = string.Empty;

        public bool MustChangePassword { get; set; } = true;

        public bool Active { get; set; } = true;
    }

    public class TeamMemberResetPasswordVm
    {
        public int Id { get; set; }

        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters.")]
        public string NewPassword { get; set; } = string.Empty;

        public bool MustChangePassword { get; set; } = true;
    }

    public class ChangePasswordVm
    {
        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required]
        public string NewPassword { get; set; } = string.Empty;

        [Required]
        [Compare("NewPassword")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
