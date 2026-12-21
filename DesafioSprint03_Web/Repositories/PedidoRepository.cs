
using DesafioSprint03_Web.Models;
using DesafioSprint03_Web.Data;
using Microsoft.EntityFrameworkCore;

namespace DesafioSprint03_Web.Repositories
{
    public class PedidoRepository : IPedidoRepository
    {
        private readonly AppDbContext _context;

        public PedidoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Pedido>> ListarTodos()
        {
            return await _context.Pedidos
                .Include(p => p.Usuario)

                // PRODUTOS AVULSOS
                .Include(p => p.ItensPedido)
                .ThenInclude(i => i.Lanche)

                // COMBOS
                .Include(p => p.Combos)
                .ThenInclude(c => c.Combo)

                // PRODUTOS ESCOLHIDOS DENTRO DOS COMBOS
                .Include(p => p.Combos)
                .ThenInclude(c => c.Itens)
                .ThenInclude(i => i.Lanche)

                .ToListAsync();
        }

     
        public async Task<IEnumerable<Pedido>> ListarPorUsuario(int usuarioId)
        {
            return await _context.Pedidos
                .Where(p => p.usuarioId == usuarioId)

                // PRODUTOS AVULSOS
                .Include(p => p.ItensPedido)
                .ThenInclude(i => i.Lanche)

                // COMBOS
                .Include(p => p.Combos)
                .ThenInclude(c => c.Combo)

                // PRODUTOS ESCOLHIDOS DENTRO DOS COMBOS
                .Include(p => p.Combos)
                .ThenInclude(c => c.Itens)
                .ThenInclude(i => i.Lanche)

                .ToListAsync();
        }

       
        public async Task<Pedido?> BuscarPorId(int id)
        {
            return await _context.Pedidos
                .FirstOrDefaultAsync(p => p.Id == id);
        }

       
        public async Task Adicionar(Pedido pedido)
        {
            await _context.Pedidos.AddAsync(pedido);
            await _context.SaveChangesAsync();
        }

       
        public async Task Excluir(Pedido pedido)
        {
            _context.Pedidos.Remove(pedido);
            await _context.SaveChangesAsync();
        }

      
        public async Task Atualizar(Pedido pedido)
        {
            _context.Pedidos.Update(pedido);
            await _context.SaveChangesAsync();
        }
    }
}
