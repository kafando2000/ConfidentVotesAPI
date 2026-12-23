using System.ComponentModel.DataAnnotations;
using ConfidentVotesAPI.DataValidation;

namespace ConfidentVotesAPI.Models
{
    public class Response
    {
        [Required]
        [GuidV7Required(ErrorMessage = "guid is not valid")]
        public Guid Id {get; set;} = Guid.CreateVersion7();
        [MaxLength(50_000)]
        public string Data {get; set;} = string.Empty;
        [Required]
        [GuidV7Required(ErrorMessage = "guid is not valid")]
        public Guid AuthorId {get; set;} = Guid.Empty;
        public Voter Auther {get; set;} = null!;
        [Required]
        [GuidV7Required(ErrorMessage = "guid is not valid")]
        public Guid QuestionId {get; set;} = Guid.Empty;
        public Question Question {get; set;} = null!;
    }
}