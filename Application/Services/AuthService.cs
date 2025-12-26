using Application.DTOs.Auth;
using Application.Exceptions;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwt;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwt)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwt = jwt;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        var existingUser = await _userRepository.GetByEmailAsync(request.Email);
        if (existingUser != null)
            throw new UserAlreadyExistsException();

        var hash = _passwordHasher.Hash(request.Password);
        var user = new User(request.Email, hash);

        await _userRepository.AddAsync(user);

        return new AuthResponse
        {
            Email = user.Email,
            Token = _jwt.GenerateToken(user)
        };
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email);
        if (user == null)
            throw new InvalidCredentialsException();

        var isValid = _passwordHasher.Verify(request.Password, user.PasswordHash);
        if (!isValid)
            throw new InvalidCredentialsException();

        return new AuthResponse
        {
            Email = user.Email,
            Token = _jwt.GenerateToken(user)
        };
    }
}
