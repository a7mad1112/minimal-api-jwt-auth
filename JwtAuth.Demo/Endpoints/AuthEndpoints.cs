using JwtAuth.Demo.Authentication;

namespace JwtAuth.Demo.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        app.MapPost("/login", (
            LoginRequest request,
            JwtTokenGenerator jwtTokenGenerator) =>
        {
            if (request.Username != "Ahmed" ||
                request.Password != "123456")
            {
                return Results.Unauthorized();
            }

            var token = jwtTokenGenerator.GenerateToken(request.Username);

            return Results.Ok(new
            {
                Token = token
            });
        });

        app.MapGet("/welcome", () =>
            {
                return Results.Ok(new
                {
                    Message = "Welcome! You are authorized.",
                    Date = DateTime.UtcNow
                });
            })
            .RequireAuthorization();
    }
}

public record LoginRequest(string Username, string Password);