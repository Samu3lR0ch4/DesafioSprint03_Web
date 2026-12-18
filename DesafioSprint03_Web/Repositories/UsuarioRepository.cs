
using DesafioSprint03_Web.Models;
using DesafioSprint03_Web.Data;
using Microsoft.EntityFrameworkCore;

namespace DesafioSprint03_Web.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly AppDbContext _context;

        public UsuarioRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Usuario?> BuscarPorId(int id)
        {
            return await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<Usuario?> BuscarPorNome(string nome)
        {
            return await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Nome == nome);
        }

        public async Task<Usuario?> BuscarPorEmail(string email)
        {
            return await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<IEnumerable<Usuario>> ListarTodos()
        {
            return await _context.Usuarios
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<bool> PossuiPedidos(int id)
        {
            return await _context.Pedidos
                .AnyAsync(p => p.usuarioId == id);
        }

        public async Task<int> ContarAdministradores()
        {
            return await _context.Usuarios
                .CountAsync(u => u.perfil == "Admin");
        }

        public async Task Adicionar(Usuario usuario)
        {
            await _context.Usuarios.AddAsync(usuario);
            await _context.SaveChangesAsync();
        }

        public async Task Atualizar(Usuario usuario)
        {
            _context.Usuarios.Update(usuario);
            await _context.SaveChangesAsync();
        }

        public async Task Remover(Usuario usuario)
        {
            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();
        }

        public async Task<Usuario?> BuscarPorTokenRedefinicaoSenha(string tokenHash)
        {
            return await _context.Usuarios
                .FirstOrDefaultAsync(u =>
                    u.TokenRedefinicaoSenhaHash == tokenHash);
        }
    }
}
