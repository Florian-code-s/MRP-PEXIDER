using System.Security.Cryptography;
using MRP.Http;
using MRP.Models;
using MRP.Repositories;

namespace MRP.Services;

public class AuthService
{
    private readonly IUserRepository _users;
    private readonly ITokenRepository _tokens;

    public AuthService(IUserRepository users, ITokenRepository tokens)
    {
        _users = users;
        _tokens = tokens;
    }

    public User Register(UserCredentials credentials)
    {
        var (username, password) = Validate(credentials);
        if (_users.GetByUsername(username) != null)
            throw new HttpException(409, "Username already exists");
        return _users.Create(username, PasswordHasher.Hash(password));
    }

    public string Login(UserCredentials credentials)
    {
        var (username, password) = Validate(credentials);
        var user = _users.GetByUsername(username);
        if (user == null || !PasswordHasher.Verify(password, user.PasswordHash))
            throw new HttpException(401, "Invalid username or password");

        var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
        _tokens.Save(token, user.Id);
        return token;
    }

    // Used by every protected endpoint: returns the logged-in user or throws 401.
    public User Authenticate(string? bearerToken)
    {
        if (string.IsNullOrWhiteSpace(bearerToken))
            throw new HttpException(401, "Missing bearer token");
        var userId = _tokens.GetUserIdByToken(bearerToken)
                     ?? throw new HttpException(401, "Invalid token");
        return _users.GetById(userId) ?? throw new HttpException(401, "Invalid token");
    }

    private static (string Username, string Password) Validate(UserCredentials? credentials)
    {
        if (credentials == null
            || string.IsNullOrWhiteSpace(credentials.Username)
            || string.IsNullOrWhiteSpace(credentials.Password))
            throw new HttpException(400, "Username and password are required");
                var username = credentials.Username.Trim();
        if (username.Length < 3 || username.Length > 50)
            throw new HttpException(400, "Username must be between 3 and 50 characters");
        if (credentials.Password.Length < 4)
            throw new HttpException(400, "Password must be at least 4 characters");

        return (username, credentials.Password);
    }
}