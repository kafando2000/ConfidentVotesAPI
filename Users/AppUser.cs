using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Numerics;
using ConfidentVotesAPI.DataValidation;
using Microsoft.AspNetCore.Identity;

namespace ConfidentVotesAPI.Models
{
    public class AppUser : IdentityUser<Guid>
    {
        [Required]
        [GuidV7Required(ErrorMessage = "guid is not valid")]
        public override Guid Id { get => base.Id; set => base.Id = value; }
      
        [MaxLength(100)]
        public string? FirstName { get; set; }

        [MaxLength(100)]
        public string? LastName { get; set; }

        [MaxLength(2048)]
        public string? ProfilePictureUrl { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTimeOffset CreatedOn { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? LastLogIn { get; set; } 
        public ICollection<Election> InitiatedElections { get;} = new HashSet<Election>();
        public ICollection<Voter> RelatedVoters { get;} = new HashSet<Voter>();
        public AppUser()
        {
          Id = Guid.CreateVersion7(); 
        }
    }
    public class AppUserResponseDto
    {  
        [Required]
        [GuidV7Required(ErrorMessage = "guid is not valid")]
        public Guid Id{get; set;}
        [MaxLength(100)]
        public string? FirstName { get; set; }

        [MaxLength(100)]
        public string? LastName { get; set; }

        [MaxLength(2048)]
        public string? ProfilePictureUrl { get; set; }
        public bool IsActive { get; set; } = false;
        public DateTimeOffset CreatedOn { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? LastLogIn { get; set; } 
        public ICollection<ElectionResponseDto> InitiatedElections { get; set; } = new HashSet<ElectionResponseDto>();
        public ICollection<VoterResponseDto> RelatedVoters { get; set;} = new HashSet<VoterResponseDto>();
    }
     public class RegisterRequestDto
    {   
        [MaxLength(100)]
        public   string FirstName {get; set;} = string.Empty;

        [MaxLength(100)]
        public   string LastName {get; set;} = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public  string Email {get; set;} = string.Empty;

        [MaxLength(100)]
        [Required]
        [RegularExpression(
                @"^[a-zA-Z0-9](?:[a-zA-Z0-9._]{1,18}[a-zA-Z0-9])$",
                ErrorMessage = @"user name must contain only letter, number, dots and underscore,
                must start and end with letter or number
                 "
        )]
        public  string UserName {get; set;} = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters long.")]
        [RegularExpression(
                @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).+$",
                ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, one number, and one special character."
        )]
        [DataType(DataType.Password)]
        public   string Password {get; set;} = string.Empty;

        [Required(ErrorMessage = "Please confirm your password.")]
        [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
        [DataType(DataType.Password)]
        public  string PasswordConfirm {get; set;} = string.Empty;
    }
     public class LoginRequestDto
    {   
        [Required]
        public required string Login {get; set;}
        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters long.")]
        [DataType(DataType.Password)]
        public   string Password {get; set;} = string.Empty;

    }

     public class PasswordUpdateRequestDto
    {   
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        /// email of the user asking for password update
        public  string Email {get; set;} = string.Empty;

        [Required(ErrorMessage = "Hold Password is required.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Hold Password must be at least 8 characters long.")]
        [DataType(DataType.Password)]
        /// the hold password
        public   string HoldPassword {get; set;} = string.Empty;
        [Required(ErrorMessage = "New Password is required.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "New Password must be at least 8 characters long.")]
        [DataType(DataType.Password)]
        // the new password
        public   string NewPassword {get; set;} = string.Empty;

    }
    public class EmailConfirmRequestDto
    {    
        // optCode    
         [Required, StringLength(maximumLength: 6, MinimumLength = 6)] 
         public string OtpCode { get; set; } = string.Empty;
        // user email
        [Required, EmailAddress] 
        public string Email { get; set; } = string.Empty;
    }

    public class PasswordChangeRequestDto
    {
        [Required, EmailAddress] 
        public string Email { get; set; } = string.Empty;
        [Required(ErrorMessage = "New Password is required.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "New Password must be at least 8 characters long.")]
        [DataType(DataType.Password)]
        public   string HoldPassword {get; set;} = string.Empty;
        [Required(ErrorMessage = "New Password is required.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "New Password must be at least 8 characters long.")]
        [DataType(DataType.Password)]
        // the new password
        public   string NewPassword {get; set;} = string.Empty;
        
    }
    public class ForgottenPasswordChangeDto
    {
        [Required, EmailAddress] 
        public string Email { get; set; } = string.Empty;
        [Required(ErrorMessage = "Reset Token is required")]
        public   string ResetToken {get; set;} = string.Empty;
        [Required(ErrorMessage = "New Password is required.")]
        [StringLength(100, MinimumLength = 8,
         ErrorMessage = "New Password must be at least 8 characters long.")]
        [DataType(DataType.Password)]
        // the new password
        public   string NewPassword {get; set;} = string.Empty;
        
    }
    public class UserEmail
    {
        [Required, EmailAddress] 
        public string Email { get; set; } = string.Empty;
    }
}