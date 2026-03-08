namespace LTL.Common.Contracts.Responses
{
    public class KDefinitions
    {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public string Category { get; set; }
            public DateTime CreatedAt { get; set; }
            public DateTime UpdatedAt { get; set; }
            public Guid OwnerId { get; set; }
    }
}
