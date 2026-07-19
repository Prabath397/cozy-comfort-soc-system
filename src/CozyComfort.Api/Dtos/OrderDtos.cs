namespace CozyComfort.Api.Dtos;

public sealed record CreateOrderRequest(
    string CustomerName,
    string CustomerEmail,
    int BlanketModelId,
    int Quantity);

public sealed record NotifyCustomerRequest(string? Message);
