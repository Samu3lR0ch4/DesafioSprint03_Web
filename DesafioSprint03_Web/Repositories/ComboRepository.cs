
using Microsoft.EntityFrameworkCore;
using DesafioSprint03_Web.Data;
using DesafioSprint03_Web.Models;

namespace DesafioSprint03_Web.Repositories
{
    public class ComboRepository : IComboRepository
    {
        private readonly AppDbContext _context;

        public ComboRepository(AppDbContext context)
        {
            _context = context;
        }

      
        public async Task<IEnumerable<Combo>> ListarTodos()
        {
            return await _context.Combos
                .Include(c => c.Itens)
                .AsNoTracking()
                .ToListAsync();
        }

  
        public async Task<Combo?> BuscarPorId(int id)
        {
            return await _context.Combos
                .Include(c => c.Itens)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

      
        public async Task Adicionar(Combo combo)
        {
            await _context.Combos.AddAsync(combo);
            await _context.SaveChangesAsync();
        }

       
        public async Task Atualizar(Combo combo)
        {
            await _context.SaveChangesAsync();
        }

       
        public async Task Excluir(Combo combo)
        {
            _context.Combos.Remove(combo);
            await _context.SaveChangesAsync();
        }
    }
}
