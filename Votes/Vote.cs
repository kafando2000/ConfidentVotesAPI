using System.ComponentModel.DataAnnotations;
using ConfidentVotesAPI.DataValidation;
namespace ConfidentVotesAPI.Models
{
    public class Vote
    {
        
        [Required]
        [GuidV7Required(ErrorMessage = "guid is not valid")]
        public  Guid Id {get; set;} = Guid.CreateVersion7();
        // voter confidence in choose their option
        [Range(0.01, 1.0)]
        [Required]
        public double Confidence {get; set;} = 1.0; // 100% confident

        // foreign keys of person and election
        // they will be unique combination
        [Required]
        [GuidV7Required(ErrorMessage = "guid is not valid")]
        public  Guid VoterId {get; set;} = Guid.Empty;

        [Required]
        [GuidV7Required(ErrorMessage = "guid is not valid")]
        public  Guid OptionId {get; set;} = Guid.Empty;
        public Voter Voter {get;} = null!;
        public Option Option {get;} = null!;
        // date of vote
        [Required]
        public  DateTimeOffset VotedOn{get; set;} = DateTimeOffset.UtcNow;
        public VoteResponseDto ToResponse()
        {
            return new VoteResponseDto
            {
                Id = Id,
                Confidence = Confidence,
                VoterId = VoterId,
                OptionId = OptionId,
                VotedOn = VotedOn
            };
        }
    }
     public class VoteRequestDto
    {
        [Range(1.0, 10.0)]
        public double Confidence {get; set;} = 1.0; // 100% confident

        [Required]
        [GuidV7Required(ErrorMessage = "guid is not valid")]
        public  Guid VoterId {get; set;} = Guid.Empty;
        [Required]
        [GuidV7Required(ErrorMessage = "guid is not valid")]
        public  Guid OptionId {get; set;} = Guid.Empty;
        public Vote ToVote()
        {
            return new Vote
            {
                Confidence = Confidence,
                VoterId = VoterId,
                OptionId = OptionId
            };
        }
    }
     public class VoteResponseDto
    {
        [Required]
        [GuidV7Required(ErrorMessage = "guid is not valid")]
        public  Guid Id {get; set;}
        [Range(1.0, 10.0)]
        public double Confidence {get; set;} = 1.0; // 100% confident
        [Required]
        [GuidV7Required(ErrorMessage = "guid is not valid")]
        public  Guid VoterId {get; set;} = Guid.Empty;
        [Required]
        [GuidV7Required(ErrorMessage = "guid is not valid")]
        public  Guid OptionId {get; set;} = Guid.Empty;
        public  DateTimeOffset VotedOn{get; set;} = DateTimeOffset.UtcNow;
        public Vote ToVote()
        {
            return new Vote
            {
                Id = Id,
                Confidence = Confidence,
                VoterId = VoterId,
                OptionId = OptionId,
                VotedOn = VotedOn
            };
        }
    }
}