
using DesafioSprint03_Web.DTOs;
using DesafioSprint03_Web.Models;
using DesafioSprint03_Web.Repositories;
using Microsoft.AspNetCore.Identity;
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

        private readonly PasswordHasher<Usuario> _passwordHasher = new();

        public AuthService(
            IUsuarioRepository usuarioRepository,
            IConfiguration configuration,
            IEmailService emailService)
        {
            _usuarioRepository = usuarioRepository;
            _configuration = configuration;
            _emailService = emailService;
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

        public async Task SolicitarRecuperacaoSenha(
            SolicitarRecuperacaoSenhaDTO dto)
        {
            var usuario = await _usuarioRepository.BuscarPorEmail(dto.Email);

            if (usuario == null)
                return;

            var tokenBytes = RandomNumberGenerator.GetBytes(32);

            var token = Convert.ToBase64String(tokenBytes)
                .Replace("+", "-")
                .Replace("/", "_")
                .Replace("=", "");

            var tokenHash = Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(token)));

            usuario.TokenRedefinicaoSenhaHash = tokenHash;

            usuario.TokenRedefinicaoSenhaExpiraEmUtc =
                DateTime.UtcNow.AddMinutes(30);

            await _usuarioRepository.Atualizar(usuario);

            var frontendUrl = (
                _configuration["Frontend:Url"]
                ?? "https://conenobre.vercel.app"
            ).TrimEnd('/');

            var link = $"{frontendUrl}/redefinir-senha?token={Uri.EscapeDataString(token)}";

            var mensagem = $@"
                <div style='font-family:Arial,sans-serif;max-width:600px;margin:auto;color:#492719;'>
                    <h2>Cone Nobre</h2>
                    <h3>Redefinição de senha</h3>
                    <p>Olá, {System.Net.WebUtility.HtmlEncode(usuario.Nome)}!</p>
                    <p>Recebemos uma solicitação para redefinir sua senha.</p>
                    <p>Clique no botão abaixo para cadastrar uma nova senha:</p>
                    <p style='margin:30px 0;'>
                        <a href='{link}'
                           style='background:#713D27;color:white;padding:14px 24px;text-decoration:none;border-radius:8px;'>
                            Redefinir minha senha
                        </a>
                    </p>
                    <p>Este link expira em 30 minutos e só pode ser utilizado uma vez.</p>
                    <p>Se você não solicitou essa alteração, ignore este e-mail.</p>
                    <p>Equipe Cone Nobre</p>
                </div>";

            try
            {
                await _emailService.EnviarEmailAsync(
                    usuario.Email,
                    "Redefinição de senha - Cone Nobre",
                    mensagem);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERRO SMTP: {ex}");

                usuario.TokenRedefinicaoSenhaHash = null;
                usuario.TokenRedefinicaoSenhaExpiraEmUtc = null;

                await _usuarioRepository.Atualizar(usuario);

                throw;
            }
        }

        public async Task RedefinirSenha(RedefinirSenhaDTO dto)
        {
            var tokenHash = Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(dto.Token)));

            var usuario =
                await _usuarioRepository.BuscarPorTokenRedefinicaoSenha(
                    tokenHash);

            if (usuario == null ||
                usuario.TokenRedefinicaoSenhaExpiraEmUtc == null ||
                usuario.TokenRedefinicaoSenhaExpiraEmUtc <= DateTime.UtcNow)
            {
                throw new Exception(
                    "Link inválido ou expirado. Solicite uma nova recuperação de senha.");
            }

            usuario.Senha =
                _passwordHasher.HashPassword(usuario, dto.NovaSenha);

            usuario.TokenRedefinicaoSenhaHash = null;
            usuario.TokenRedefinicaoSenhaExpiraEmUtc = null;

            await _usuarioRepository.Atualizar(usuario);
        }
    }
}
