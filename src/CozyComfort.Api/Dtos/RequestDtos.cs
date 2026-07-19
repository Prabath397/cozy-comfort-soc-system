namespace CozyComfort.Api.Dtos;

public sealed record CreateServiceRequest(
    string SourceRole,
    string TargetRole,
    int BlanketModelId,
    int Quantity,
    int? RelatedOrderId,
    string? Notes);

public sealed record ResolveRequestDto(string? Notes);
