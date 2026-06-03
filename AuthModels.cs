namespace ai_net_startup;

public record LoginRequest(string Username, string Password);

public record LoginResponse(string Token, string TokenType, DateTimeOffset ExpiresAt);

public record ErrorResponse(string Error);
