namespace ConfidentVotesAPI.DataValidation
{
    using System.ComponentModel.DataAnnotations;

    public class GuidV7RequiredAttribute : ValidationAttribute
    {
        public GuidV7RequiredAttribute() 
            : base("Guid defualt value is not accepted") { }

        public override bool IsValid(object? value)
        {
            // Let [Required] handle nulls if the property is Guid?
            if (value is null) return true; 
            return value is Guid guid && guid != Guid.Empty && guid.Version == 7;
        }
    }
}