using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.SqlTypes;
using ConfidentVotesAPI.DataValidation;

namespace ConfidentVotesAPI.Models
{
    public class Voter
    {   
        [Required]
        [GuidV7Required(ErrorMessage = "guid is not valid")]
        public  Guid Id{get; set;} = Guid.CreateVersion7();
        [Required]
        [Range(0.5, double.MaxValue)]
        public double Weight{get; set;} = 1.0;
        [Required]
        public bool HasVoted {get; set;} = false;
        [Required]
        [GuidV7Required(ErrorMessage = "guid is not valid")]
        public  Guid ElectionId  {get; set;} = Guid.Empty;
        [Required]
        [GuidV7Required(ErrorMessage = "guid is not valid")]
        public  Guid AppUserId  {get; set;} = Guid.Empty;
        public Election Election {get; set;} = null!;
        public AppUser AppUser {get; set;} = null!;
        public Vote? Vote {get;}
        public ICollection<Response> Responses = new HashSet<Response>();
        public VoterResponseDto ToResponse()
        {
            return new VoterResponseDto
            {
                Id = Id,
                Weight = Weight,
                ElectionId = ElectionId,
                AppUserId = AppUserId

            };
        }
         public VoterRequestDto ToRequest()
        {
            return new VoterRequestDto
            {
                Weight = Weight,
                ElectionId = ElectionId,
                AppUserId = AppUserId

            };
        }
    }
    public class VoterRequestDto
    {   
        [Required]
        [Range(0.5, double.MaxValue)]
        public double Weight{get; set;} = 1.0;
        [Required]
        [GuidV7Required(ErrorMessage = "guid is not valid")]
        public  Guid ElectionId  {get; set;} = Guid.Empty;
        [Required]
        [GuidV7Required(ErrorMessage = "guid is not valid")]
        public  Guid AppUserId  {get; set;} = Guid.Empty;
         public Voter ToVoter()
        {
            return new Voter
            {
                Weight = Weight,
                ElectionId = ElectionId,
                AppUserId = AppUserId

            };
        }
    }
     public class VoterResponseDto
    {  
        [Required]
        [GuidV7Required(ErrorMessage = "guid is not valid")] 
        public  Guid Id{get; set;} = Guid.Empty;
        public double Weight{get; set;} = 1.0;
        [Required]
        [GuidV7Required(ErrorMessage = "guid is not valid")]
        public  Guid ElectionId  {get; set;} = Guid.Empty;
        [Required]
        [GuidV7Required(ErrorMessage = "guid is not valid")]
        public  Guid AppUserId  {get; set;} = Guid.Empty;
        public Voter ToVoter()
        {
            return new Voter
            {
                Id = Id,
                Weight = Weight,
                ElectionId = ElectionId,
                AppUserId = AppUserId

            };
        }
    }
}