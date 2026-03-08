using System.ComponentModel.DataAnnotations;

namespace LTL.Common.Contracts.Requests
{

    // ALL OF THE BELOW ARE WHAT MUST BE PASSED IN AS AN OBJECT TO RETRIEVE DATE.

    public record GetKDefinitionRequest
    {
        [Required]
        public required int Id { get; set; }
    }

    public record GetAllKDefinitionRequest
    {
        
    }

    public record AddKDefinitionRequest
    {
        [Required]
        [StringLength(100)]
        public required string Name { get; set; }
        [Required]
        [StringLength(5000)]
        public required string Description { get; set; }
        [Required]
        [StringLength(100)]
        public required string Category { get; set; }
        [Required]
        public required Guid OwnerId { get; set; }
    }

    public record PutKDefinitionRequest
    {
        //todo
    }

    public record DeleteKDefinitionRequest
    {
        // todo
    }
}
