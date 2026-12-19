
using DesafioSprint03_Web.DTOs;
using DesafioSprint03_Web.Models;
using DesafioSprint03_Web.Repositories;
using DesafioSprint03_Web.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace DesafioSprint03_Web.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;
        private readonly AppDbContext _context;

        private readonly PasswordHasher<Usuario> _passwordHasher = new();

        public AuthService(
            IUsuarioRepository usuarioRepository,
            IConfiguration configuration,
            IEmailService emailService,
            AppDbContext context)
        {
            _usuarioRepository = usuarioRepository;
            _configuration = configuration;
            _emailService = emailService;
            _context = context;
        }

        public async Task Registrar(RegistroDTO dto)
        {
            var usuarioExistente =
                await _usuarioRepository.BuscarPorNome(dto.Usuario);

            if (usuarioExistente != null)
                throw new Exception("Usuário já existe.");

            var emailExistente =
                await _usuarioRepository.BuscarPorEmail(dto.Email);

            if (emailExistente != null)
                throw new Exception("E-mail já cadastrado.");

            var novoUsuario = new Usuario
            {
                Nome = dto.Usuario,
                Email = dto.Email,
                Telefone = dto.Telefone,
                perfil = "Cliente"
            };

            novoUsuario.Senha =
                _passwordHasher.HashPassword(novoUsuario, dto.Senha);

            await _usuarioRepository.Adicionar(novoUsuario);
        }

        public async Task RegistrarAdmin(RegistroDTO dto)
        {
            var usuarioExistente =
                await _usuarioRepository.BuscarPorNome(dto.Usuario);

            if (usuarioExistente != null)
                throw new Exception("Usuário já existe.");

            var emailExistente =
                await _usuarioRepository.BuscarPorEmail(dto.Email);

            if (emailExistente != null)
                throw new Exception("E-mail já cadastrado.");

            var novoAdmin = new Usuario
            {
                Nome = dto.Usuario,
                Email = dto.Email,
                Telefone = dto.Telefone,
                perfil = "Admin"
            };

            novoAdmin.Senha =
                _passwordHasher.HashPassword(novoAdmin, dto.Senha);

            await _usuarioRepository.Adicionar(novoAdmin);
        }

        public async Task<string> Login(LoginDTO dto)
        {
            var usuario =
                await _usuarioRepository.BuscarPorNome(dto.Usuario);

            if (usuario == null)
                throw new UnauthorizedAccessException(
                    "Usuário não encontrado.");

            var resultadoVerificacao =
                _passwordHasher.VerifyHashedPassword(
                    usuario, usuario.Senha, dto.Senha);

            if (resultadoVerificacao ==
                PasswordVerificationResult.Failed)
            {
                throw new UnauthorizedAccessException("Senha incorreta.");
            }

            var key = Encoding.ASCII.GetBytes(
                _configuration["Jwt:Key"]!);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(
                        ClaimTypes.NameIdentifier,
                        usuario.Id.ToString()),

                    new Claim(ClaimTypes.Name, usuario.Nome),

                    new Claim(ClaimTypes.Role, usuario.perfil)
                }),

                Expires = DateTime.UtcNow.AddHours(1),

                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature),

                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"]
            };

            var tokenHandler = new JwtSecurityTokenHandler();

            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }

        // SOLICITAR RECUPERAÇÃO DE SENHA
        public async Task SolicitarRecuperacaoSenha(
            SolicitarRecuperacaoSenhaDTO dto)
        {
            var usuario = await _usuarioRepository.BuscarPorEmail(dto.Email);

            // Não revela se o e-mail está cadastrado.
            if (usuario == null)
                return;

            var frontendUrl = _configuration["FRONTEND_URL"];

            if (string.IsNullOrWhiteSpace(frontendUrl))
                throw new Exception("A URL do site não foi configurada.");

            // Remove solicitações anteriores do usuário.
            var recuperacoesAntigas = await _context.RecuperacoesSenha
                .Where(r => r.UsuarioId == usuario.Id && !r.Usado)
                .ToListAsync();

            _context.RecuperacoesSenha.RemoveRange(recuperacoesAntigas);

            // Gera token seguro.
            var bytesToken = RandomNumberGenerator.GetBytes(32);

            var token = Convert.ToBase64String(bytesToken)
                .Replace("+", "-")
                .Replace("/", "_")
                .Replace("=", "");

            // Armazena somente o hash do token.
            var tokenHash = Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(token)));

            var recuperacao = new RecuperacaoSenha
            {
                UsuarioId = usuario.Id,
                TokenHash = tokenHash,
                ExpiraEm = DateTime.UtcNow.AddMinutes(30),
                Usado = false,
                DataCriacao = DateTime.UtcNow
            };

            await _context.RecuperacoesSenha.AddAsync(recuperacao);
            await _context.SaveChangesAsync();

            var link = $"{frontendUrl.TrimEnd('/')}/redefinir-senha?token={Uri.EscapeDataString(token)}";

            await _emailService.EnviarEmailRecuperacao(
                usuario.Email,
                usuario.Nome,
                link);
        }

        // REDEFINIR SENHA
        public async Task RedefinirSenha(RedefinirSenhaDTO dto)
        {
            var tokenHash = Convert.ToHexString(
                SHA256.HashData(
                    Encoding.UTF8.GetBytes(dto.Token)));

            var recuperacao = await _context.RecuperacoesSenha
                .Include(r => r.Usuario)
                .FirstOrDefaultAsync(r => r.TokenHash == tokenHash);

            if (recuperacao == null ||
                recuperacao.Usado ||
                recuperacao.ExpiraEm <= DateTime.UtcNow ||
                recuperacao.Usuario == null)
            {
                throw new Exception(
                    "Link de recuperação inválido ou expirado.");
            }

            var usuario = recuperacao.Usuario;

            usuario.Senha = _passwordHasher.HashPassword(
                usuario,
                dto.NovaSenha);

            recuperacao.Usado = true;

            await _context.SaveChangesAsync();
        }
    }
}
