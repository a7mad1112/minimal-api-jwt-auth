using System.Text;
using JwtAuth.Demo.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

var issuer = builder.Configuration["Jwt:Issuer"]
             ?? throw new InvalidOperationException("JWT issuer is missing.");

var audience = builder.Configuration["Jwt:Audience"]
               ?? throw new InvalidOperationException("JWT audience is missing.");

var secretKey = builder.Configuration["Jwt:SecretKey"]
                ?? throw new InvalidOperationException("JWT secret key is missing.");

builder.Services.AddSingleton<JwtTokenGenerator>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = issuer,

            ValidateAudience = true,
            ValidAudience = audience,

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(secretKey)),

            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapPost("/login", (
    LoginRequest request,
    JwtTokenGenerator jwtTokenGenerator) =>
{
    if (request.Username != "Ahmed" || request.Password != "123456")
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

app.Run();

record LoginRequest(string Username, string Password);