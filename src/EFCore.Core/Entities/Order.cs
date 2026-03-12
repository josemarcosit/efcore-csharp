namespace EFCore.Core.Entities
{
    public class Order
    {
        public Guid Id { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public decimal Total { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
