namespace CloudScale.Api.Models
{
    public class Transaction
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string SourceAccount { get; set; } = string.Empty;

        public string DestinationAccount { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public string Currency { get; set; } = "NGN";

        public string Description { get; set; } = string.Empty;

        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set;} = DateTime.UtcNow;
    }
}
