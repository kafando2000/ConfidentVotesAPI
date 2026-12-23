using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using ConfidentVotesAPI.DataValidation;

namespace ConfidentVotesAPI.Models
{
    public class Option
    {   
        [Required]
        [GuidV7Required(ErrorMessage = "guid is not valid")]
        public Guid Id {get; set;} = Guid.CreateVersion7();
        [Required]
        [MaxLength(200)]
        [MinLength(2)]
        public string  Title {get; set;} = string.Empty;
        [Required]
        [GuidV7Required(ErrorMessage = "guid is not valid")]
        public Guid ElectionId  {get; set;} = Guid.Empty;
        public Election Election {get; set;} = null!;
        public ICollection<Vote> Votes {get;} = new HashSet<Vote>();
        public OptionResponseDto ToResponse()
        {
            return new OptionResponseDto
            {
                Id = Id,
                Title =Title,
                ElectionId = ElectionId,
                Votes = Votes.Select(vote => vote.ToResponse()).ToHashSet()
            };
        }
    }
    public class OptionRequestDto
    {   
        [Required]
        [MaxLength(200)]
        [MinLength(2)]
        public  string  Title {get; set;} = string.Empty;
        [Required]
        [GuidV7Required(ErrorMessage = "guid is not valid")]
        public  Guid ElectionId  {get; set;} = Guid.Empty;
        public Option ToOption()
        {
            return new Option
            {
                Title = Title,
                ElectionId = ElectionId 
            };
        }
    }
    public class OptionResponseDto
    {   
        [Required]
        [GuidV7Required(ErrorMessage = "guid is not valid")]
        public Guid Id {get; set;}  = Guid.Empty; 
        [Required]
        [GuidV7Required(ErrorMessage = "guid is not valid")]     
        public  Guid ElectionId  {get; set;} = Guid.Empty;
        public required string  Title {get; set;} = string.Empty;
        public ICollection<VoteResponseDto> Votes {get; set;} = new HashSet<VoteResponseDto>();
    }
}