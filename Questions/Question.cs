using System.ComponentModel.DataAnnotations;
using ConfidentVotesAPI.DataValidation;

namespace ConfidentVotesAPI.Models
{
    public class Question
    {
        [Required]
        [GuidV7Required(ErrorMessage = "guid is not valid")]
        public Guid Id {get; set;} = Guid.CreateVersion7();
        [Required(ErrorMessage = "title is Required")]
        [MaxLength(500)]
        public string Title {get; set;} = string.Empty;
        [MaxLength(5000)]
        public string Description {get; set;} = string.Empty;
        [Required]
        [GuidV7Required(ErrorMessage = "guid is not valid")]
        public Guid ElectionId {get; set;} = Guid.Empty;
        public Election Election {get; set;} = null!;

        public ICollection<Response> Responses {get; set;} = new HashSet<Response>();


    }
}