namespace ai_net_startup;

public record LoginRequest(string Username, string Password);
public record LoginResponse(string Token);
public record User(string Username);
