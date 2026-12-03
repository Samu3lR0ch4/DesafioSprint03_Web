
using DesafioSprint03_Web.Repositories;
using DesafioSprint03_Web.Models;
using DesafioSprint03_Web.DTOs;

namespace DesafioSprint03_Web.Services
{
    public class PedidoService : IPedidoService
    {
        private readonly IPedidoRepository _pedidoRepository;
        private readonly ILancheRepository _lancheRepository;

        public PedidoService(
            IPedidoRepository pedidoRepository,
            ILancheRepository lancheRepository)
        {
            _pedidoRepository = pedidoRepository;
            _lancheRepository = lancheRepository;
        }

        public async Task<IEnumerable<Pedido>> ListarTodos()
        {
            return await _pedidoRepository.ListarTodos();
        }

        public async Task<IEnumerable<Pedido>> ListarPorUsuario(int usuarioId)
        {
            return await _pedidoRepository.ListarPorUsuario(usuarioId);
        }

        // CRIAR PEDIDO
        public async Task Criar(PedidoDTO pedidoDTO, int usuarioId)
        {
            var formasPermitidas = new[]
            {
                "Pix",
                "Dinheiro",
                "Cartão de crédito",
                "Cartão de débito"
            };

            if (!formasPermitidas.Contains(
                pedidoDTO.FormaPagamento,
                StringComparer.OrdinalIgnoreCase))
            {
                throw new Exception("Forma de pagamento inválida.");
            }

            if (pedidoDTO.Itens == null || !pedidoDTO.Itens.Any())
            {
                throw new Exception("O pedido precisa ter pelo menos um lanche.");
            }

            var pedido = new Pedido
            {
                usuarioId = usuarioId,
                FormaPagamento = pedidoDTO.FormaPagamento,
                Status = "Pendente",
                DataPedido = DateTime.Now,
                ValorTotal = 0
            };

            foreach (var itemDTO in pedidoDTO.Itens)
            {
                if (itemDTO.Quantidade <= 0)
                {
                    throw new Exception("A quantidade deve ser maior que zero.");
                }

                var lanche = await _lancheRepository.BuscarPorId(itemDTO.LancheId);

                if (lanche == null)
                {
                    throw new Exception(
                        $"Lanche com ID {itemDTO.LancheId} não encontrado.");
                }

                if (!lanche.disponivel)
                {
                    throw new Exception(
                        $"O lanche {lanche.nome} não está disponível.");
                }

                var itemPedido = new ItemPedido
                {
                    LancheId = lanche.Id,
                    Quantidade = itemDTO.Quantidade,
                    PrecoUnitario = lanche.preco
                };

                pedido.ItensPedido.Add(itemPedido);

                pedido.ValorTotal += lanche.preco * itemDTO.Quantidade;
            }

            await _pedidoRepository.Adicionar(pedido);
        }

        // EXCLUIR PEDIDO
        public async Task Excluir(int id)
        {
            var pedido = await _pedidoRepository.BuscarPorId(id);

            if (pedido == null)
            {
                throw new Exception("Pedido não encontrado.");
            }

            await _pedidoRepository.Excluir(pedido);
        }

        // ATUALIZAR STATUS DO PEDIDO
        public async Task AtualizarStatus(int id, string status)
        {
            var statusPermitidos = new[]
            {
                "Pendente",
                "Em preparo",
                "Saiu para entrega",
                "Entregue"
            };

            if (string.IsNullOrWhiteSpace(status) ||
                !statusPermitidos.Contains(
                    status,
                    StringComparer.OrdinalIgnoreCase))
            {
                throw new Exception("Status inválido.");
            }

            var pedido = await _pedidoRepository.BuscarPorId(id);

            if (pedido == null)
            {
                throw new Exception("Pedido não encontrado.");
            }

            pedido.Status = statusPermitidos.First(
                s => s.Equals(status, StringComparison.OrdinalIgnoreCase)
            );

            await _pedidoRepository.Atualizar(pedido);
        }
    }
}
