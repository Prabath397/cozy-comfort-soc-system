namespace CozyComfort.Api.Dtos;

public sealed record LoginRequest(string Username, string Password, string Role);
public sealed record LoginResponse(string Token, string Username, string Role, string DisplayName);
