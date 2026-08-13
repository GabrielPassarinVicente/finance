using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using FinanceFlow.Application.DTOs;
using FinanceFlow.Application.Interfaces;
using FinanceFlow.Domain.Entities;
using FinanceFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;

namespace FinanceFlow.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public AuthService(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Email == request.Email.ToLower())
            ?? throw new UnauthorizedAccessException("Email ou senha inválidos.");

        if (!VerificarSenha(request.Senha, usuario.SenhaHash))
            throw new UnauthorizedAccessException("Email ou senha inválidos.");

        if (EhHashLegado(usuario.SenhaHash))
        {
            usuario.SenhaHash = HashSenha(request.Senha);
            await _db.SaveChangesAsync();
        }

        return new AuthResponse(GerarToken(usuario), usuario.Nome, usuario.Email, usuario.Id);
    }

    public async Task<AuthResponse> CadastrarAsync(CadastroRequest request)
    {
        var emailJaExiste = await _db.Usuarios.AnyAsync(u => u.Email == request.Email.ToLower());
        if (emailJaExiste)
            throw new InvalidOperationException("E-mail já cadastrado.");

        var usuario = new Usuario
        {
            Nome = request.Nome,
            Email = request.Email.ToLower(),
            SenhaHash = HashSenha(request.Senha)
        };

        _db.Usuarios.Add(usuario);
        await _db.SaveChangesAsync();

        await DbSeeder.SeedCategoriasAsync(_db, usuario.Id);

        return new AuthResponse(GerarToken(usuario), usuario.Nome, usuario.Email, usuario.Id);
    }

    private string GerarToken(Usuario usuario)
    {
        var secret = _config["JWT_SECRET"] ?? throw new InvalidOperationException("JWT_SECRET não configurado.");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiry = int.Parse(_config["JWT_EXPIRY_HOURS"] ?? "24");

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.Nome),
            new Claim(ClaimTypes.Email, usuario.Email),
        };

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddHours(expiry),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static string HashSenha(string senha) =>
        BCrypt.Net.BCrypt.HashPassword(senha);

    private static bool VerificarSenha(string senha, string hash) =>
        EhHashLegado(hash) ? HashSenhaLegado(senha) == hash : BCrypt.Net.BCrypt.Verify(senha, hash);

    // Hashes antigos eram SHA-256 sem salt (Base64, sem o prefixo "$2" do BCrypt).
    // Mantido só para validar contas existentes; o hash é migrado para BCrypt no login seguinte.
    private static bool EhHashLegado(string hash) => !hash.StartsWith("$2");

    private static string HashSenhaLegado(string senha)
    {
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(senha);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }
}

