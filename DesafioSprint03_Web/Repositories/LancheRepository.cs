
using DesafioSprint03_Web.Models;
using DesafioSprint03_Web.Data;
using Microsoft.EntityFrameworkCore;

namespace DesafioSprint03_Web.Repositories
{
    public class LancheRepository : ILancheRepository
    {
        private readonly AppDbContext _context;

        public LancheRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Lanche>> ListarTodos()
        {
            return await _context.Lanches
                .Include(i => i.ItensPedido)
                .ToListAsync();
        }

        public async Task Adicionar(Lanche lanche)
        {
            await _context.Lanches.AddAsync(lanche);
            await _context.SaveChangesAsync();
        }

        public async Task<Lanche?> BuscarPorId(int id)
        {
            return await _context.Lanches.FindAsync(id);
        }

        public async Task<Lanche?> BuscarPorDados(
            string nome, string categoria, string descricao)
        {
            return await _context.Lanches.FirstOrDefaultAsync(l =>
                l.nome.ToLower() == nome.ToLower() &&
                l.categoria.ToLower() == categoria.ToLower() &&
                l.descricao.ToLower() == descricao.ToLower());
        }

        public async Task Atulizar(Lanche lanche)
        {
            _context.Lanches.Update(lanche);
            await _context.SaveChangesAsync();
        }

        public async Task Remover(Lanche lanche)
        {
            _context.Lanches.Remove(lanche);
            await _context.SaveChangesAsync();
        }
    }
}
