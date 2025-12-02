using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ChocoGenerator.API.Models;
using ChocoGenerator.API.Settings;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;

namespace ChocoGenerator.API.Services;

public class AuthService
{
    private readonly IMongoCollection<User> _usersCollection;
    private readonly string _jwtSecret;

    public AuthService(IOptions<MongoDbSettings> mongoDbSettings, IConfiguration configuration)
    {
        var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
        var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);

        _usersCollection = mongoDatabase.GetCollection<User>("Users");
        _jwtSecret = configuration.GetValue<string>("JwtSettings:Secret") ?? "SuperSecretKeyThatShouldBeInEnvVarsButIsHereForDev";
    }

    public async Task<User?> RegisterAsync(string name, string email, string password)
    {
        var existingUser = await _usersCollection.Find(x => x.Email == email).FirstOrDefaultAsync();
        if (existingUser != null)
        {
            return null; // User already exists
        }

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

        var newUser = new User
        {
            Name = name,
            Email = email,
            PasswordHash = passwordHash
        };

        await _usersCollection.InsertOneAsync(newUser);
        return newUser;
    }

    public async Task<string?> LoginAsync(string email, string password)
    {
        var user = await _usersCollection.Find(x => x.Email == email).FirstOrDefaultAsync();
        if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
        {
            return null;
        }

        return GenerateJwtToken(user);
    }

    private string GenerateJwtToken(User user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_jwtSecret);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id!),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email)
            }),
            Expires = DateTime.UtcNow.AddDays(7),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}
