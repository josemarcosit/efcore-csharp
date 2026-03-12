namespace EFCore.Core.Responses
{
    public record OrderResponse(
     Guid Id,
     string CustomerName,
     decimal Total,
     DateTime CreatedAt
    );
}
