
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

        public async Task<IEnumerable<UsuarioResponseDTO>> ListarTodos()
        {
            return (await _repo.ListarTodos()).Select(u =>
                new UsuarioResponseDTO
                {
                    Id = u.Id,
                    Nome = u.Nome,
                    Email = u.Email,
                    Telefone = u.Telefone,
                    perfil = u.perfil
                });
        }

        public async Task Criar(UsuarioDTO dto)
        {
            if (await _repo.BuscarPorNome(dto.Nome) != null)
                throw new InvalidOperationException(
                    "Já existe um usuário com esse nome");

            if (await _repo.BuscarPorEmail(dto.Email) != null)
                throw new InvalidOperationException(
                    "Já existe um usuário com esse e-mail");

            var usuario = new Usuario
            {
                Nome = dto.Nome,
                Email = dto.Email,
                Telefone = dto.Telefone,
                perfil = "Cliente"
            };

            usuario.Senha = _hasher.HashPassword(
                usuario, dto.Senha);

            await _repo.Adicionar(usuario);
        }

        public async Task Atualizar(int id, UsuarioAtualizarDTO dto)
        {
            var usuario = await _repo.BuscarPorId(id);

            if (usuario == null)
                throw new KeyNotFoundException(
                    "Usuário não encontrado");

            var usuarioNome = await _repo.BuscarPorNome(dto.Nome);

            if (usuarioNome != null && usuarioNome.Id != id)
                throw new InvalidOperationException(
                    "Já existe outro usuário com esse nome");

            var usuarioEmail = await _repo.BuscarPorEmail(dto.Email);

            if (usuarioEmail != null && usuarioEmail.Id != id)
                throw new InvalidOperationException(
                    "Já existe outro usuário com esse e-mail");

            usuario.Nome = dto.Nome;
            usuario.Email = dto.Email;
            usuario.Telefone = dto.Telefone;
            usuario.perfil = dto.perfil;

            if (!string.IsNullOrWhiteSpace(dto.Senha))
            {
                usuario.Senha = _hasher.HashPassword(
                    usuario, dto.Senha);
            }

            await _repo.Atualizar(usuario);
        }

        public async Task Remover(int id)
        {
            var usuario = await _repo.BuscarPorId(id);

            if (usuario == null)
                throw new KeyNotFoundException(
                    "Usuário não encontrado");

            if (await _repo.PossuiPedidos(id))
                throw new InvalidOperationException(
                    "Não é possível excluir um usuário que possui pedidos registrados");

            await _repo.Remover(usuario);
        }
    }
}
