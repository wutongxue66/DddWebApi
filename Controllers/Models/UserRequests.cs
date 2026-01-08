namespace DddWebApi.Controllers.Models;

public sealed record CreateUserRequest(string UserName, string? Email);

public sealed record UpdateUserRequest(string? UserName, string? Email);
