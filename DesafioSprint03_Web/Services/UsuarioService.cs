
using DesafioSprint03_Web.DTOs;
using DesafioSprint03_Web.Models;
using DesafioSprint03_Web.Repositories;
using Microsoft.AspNetCore.Identity;

namespace DesafioSprint03_Web.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _repo;
        private readonly PasswordHasher<Usuario> _hasher = new();

        public UsuarioService(IUsuarioRepository repo)
        {
            _repo = repo;
        }

        // BUSCAR O PRÓPRIO PERFIL
        public async Task<UsuarioResponseDTO> BuscarMeuPerfil(int usuarioId)
        {
            var usuario = await _repo.BuscarPorId(usuarioId);

            if (usuario == null)
                throw new KeyNotFoundException("Usuário não encontrado.");

            return new UsuarioResponseDTO
            {
                Id = usuario.Id,
                Nome = usuario.Nome,
                Email = usuario.Email,
                Telefone = usuario.Telefone,
                perfil = usuario.perfil,
                FotoPerfil = usuario.FotoPerfil,
                DataCadastro = usuario.DataCadastro
            };
        }

        // EDITAR O PRÓPRIO PERFIL
        public async Task AtualizarMeuPerfil(
            int usuarioId,
            UsuarioMeuPerfilDTO dto)
        {
            var usuario = await _repo.BuscarPorId(usuarioId);

            if (usuario == null)
                throw new KeyNotFoundException("Usuário não encontrado.");

            var emailNormalizado = dto.Email.Trim().ToLower();

            var usuarioEmail = await _repo.BuscarPorEmail(emailNormalizado);

            if (usuarioEmail != null && usuarioEmail.Id != usuarioId)
                throw new InvalidOperationException(
                    "Este e-mail já está sendo utilizado.");

            bool informouSenhaAtual =
                !string.IsNullOrWhiteSpace(dto.SenhaAtual);

            bool informouNovaSenha =
                !string.IsNullOrWhiteSpace(dto.NovaSenha);

            if (informouSenhaAtual != informouNovaSenha)
                throw new InvalidOperationException(
                    "Para alterar a senha, informe a senha atual e a nova senha.");

            if (informouSenhaAtual && informouNovaSenha)
            {
                var resultado = _hasher.VerifyHashedPassword(
                    usuario,
                    usuario.Senha,
                    dto.SenhaAtual!
                );

                if (resultado == PasswordVerificationResult.Failed)
                    throw new InvalidOperationException(
                        "A senha atual está incorreta.");

                usuario.Senha = _hasher.HashPassword(
                    usuario,
                    dto.NovaSenha!
                );
            }

            usuario.Nome = dto.Nome.Trim();
            usuario.Email = emailNormalizado;
            usuario.Telefone = dto.Telefone?.Trim();

            // O perfil Cliente/Admin não é alterado.
            await _repo.Atualizar(usuario);
        }

        // ALTERAR FOTO DE PERFIL
        public async Task AtualizarFotoPerfil(
            int usuarioId,
            UsuarioFotoPerfilDTO dto)
        {
            var usuario = await _repo.BuscarPorId(usuarioId);

            if (usuario == null)
                throw new KeyNotFoundException("Usuário não encontrado.");

            var foto = dto.FotoPerfil?.Trim().ToLower();

            var fotosPermitidas = new[]
            {
                "cone1",
                "cone2",
                "cone3",
                "cone4",
                "admin1",
                "admin2",
                "admin4"
            };

            if (string.IsNullOrWhiteSpace(foto) ||
                !fotosPermitidas.Contains(foto))
            {
                throw new InvalidOperationException(
                    "Foto de perfil inválida.");
            }

            usuario.FotoPerfil = foto;

            await _repo.Atualizar(usuario);
        }

        // LISTAR USUÁRIOS
        public async Task<IEnumerable<UsuarioResponseDTO>> ListarTodos()
        {
            return (await _repo.ListarTodos()).Select(u =>
                new UsuarioResponseDTO
                {
                    Id = u.Id,
                    Nome = u.Nome,
                    Email = u.Email,
                    Telefone = u.Telefone,
                    perfil = u.perfil,
                    FotoPerfil = u.FotoPerfil,
                    DataCadastro = u.DataCadastro
                });
        }

        // CRIAR USUÁRIO - CLIENTE
        public async Task Criar(UsuarioDTO dto)
        {
            var emailNormalizado = dto.Email.Trim().ToLower();

            if (await _repo.BuscarPorEmail(emailNormalizado) != null)
                throw new InvalidOperationException(
                    "Já existe um usuário com esse e-mail.");

            var usuario = new Usuario
            {
                Nome = dto.Nome.Trim(),
                Email = emailNormalizado,
                Telefone = dto.Telefone?.Trim(),
                perfil = "Cliente"
            };

            usuario.Senha = _hasher.HashPassword(
                usuario, dto.Senha);

            await _repo.Adicionar(usuario);
        }

        // CRIAR ADMINISTRADOR
        public async Task CriarAdministrador(UsuarioDTO dto)
        {
            var emailNormalizado = dto.Email.Trim().ToLower();

            if (await _repo.BuscarPorEmail(emailNormalizado) != null)
                throw new InvalidOperationException(
                    "Já existe um usuário com esse e-mail.");

            var usuario = new Usuario
            {
                Nome = dto.Nome.Trim(),
                Email = emailNormalizado,
                Telefone = dto.Telefone?.Trim(),
                perfil = "Admin"
            };

            usuario.Senha = _hasher.HashPassword(
                usuario, dto.Senha);

            await _repo.Adicionar(usuario);
        }

        // ATUALIZAR USUÁRIO - ADMIN
        public async Task Atualizar(
            int id,
            UsuarioAtualizarDTO dto,
            int administradorId)
        {
            var usuario = await _repo.BuscarPorId(id);

            if (usuario == null)
                throw new KeyNotFoundException(
                    "Usuário não encontrado.");

            if (dto.perfil != "Cliente" && dto.perfil != "Admin")
                throw new InvalidOperationException("Perfil inválido.");

            if (administradorId == id && dto.perfil != "Admin")
                throw new InvalidOperationException(
                    "Você não pode remover seu próprio perfil de administrador.");

            if (usuario.perfil == "Admin" && dto.perfil != "Admin")
            {
                var quantidadeAdmins =
                    await _repo.ContarAdministradores();

                if (quantidadeAdmins <= 1)
                    throw new InvalidOperationException(
                        "O sistema precisa ter pelo menos um administrador.");
            }

            var emailNormalizado = dto.Email.Trim().ToLower();

            var usuarioEmail = await _repo.BuscarPorEmail(emailNormalizado);

            if (usuarioEmail != null && usuarioEmail.Id != id)
                throw new InvalidOperationException(
                    "Já existe outro usuário com esse e-mail.");

            usuario.Nome = dto.Nome.Trim();
            usuario.Email = emailNormalizado;
            usuario.Telefone = dto.Telefone?.Trim();
            usuario.perfil = dto.perfil;

            if (!string.IsNullOrWhiteSpace(dto.Senha))
            {
                usuario.Senha = _hasher.HashPassword(
                    usuario, dto.Senha);
            }

            await _repo.Atualizar(usuario);
        }

        // REMOVER USUÁRIO - ADMIN
        public async Task Remover(int id, int administradorId)
        {
            var usuario = await _repo.BuscarPorId(id);

            if (usuario == null)
                throw new KeyNotFoundException(
                    "Usuário não encontrado.");

            if (id == administradorId)
                throw new InvalidOperationException(
                    "Você não pode excluir sua própria conta administrativa.");

            if (usuario.perfil == "Admin")
            {
                var quantidadeAdmins =
                    await _repo.ContarAdministradores();

                if (quantidadeAdmins <= 1)
                    throw new InvalidOperationException(
                        "Não é possível excluir o último administrador do sistema.");
            }

            if (await _repo.PossuiPedidos(id))
                throw new InvalidOperationException(
                    "Não é possível excluir um usuário que possui pedidos registrados.");

            await _repo.Remover(usuario);
        }
    }
}
