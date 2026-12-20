
using DesafioSprint03_Web.Repositories;
using DesafioSprint03_Web.Models;
using DesafioSprint03_Web.DTOs;
using System.Globalization;
using System.Text;

namespace DesafioSprint03_Web.Services
{
    public class PedidoService : IPedidoService
    {
        private readonly IPedidoRepository _pedidoRepository;
        private readonly ILancheRepository _lancheRepository;
        private readonly IComboRepository _comboRepository;
        private readonly EntregaService _entregaService;

        public PedidoService(
            IPedidoRepository pedidoRepository,
            ILancheRepository lancheRepository,
            IComboRepository comboRepository,
            EntregaService entregaService)
        {
            _pedidoRepository = pedidoRepository;
            _lancheRepository = lancheRepository;
            _comboRepository = comboRepository;
            _entregaService = entregaService;
        }

        public async Task<IEnumerable<Pedido>> ListarTodos()
        {
            return await _pedidoRepository.ListarTodos();
        }

        public async Task<IEnumerable<Pedido>> ListarPorUsuario(int usuarioId)
        {
            return await _pedidoRepository.ListarPorUsuario(usuarioId);
        }

        // NORMALIZAR CATEGORIAS
        private static string NormalizarCategoria(string? categoria)
        {
            if (string.IsNullOrWhiteSpace(categoria))
                return string.Empty;

            var texto = categoria.Trim().ToLowerInvariant();

            texto = texto.Normalize(NormalizationForm.FormD);

            var resultado = new StringBuilder();

            foreach (var caractere in texto)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(caractere)
                    != UnicodeCategory.NonSpacingMark)
                {
                    resultado.Append(caractere);
                }
            }

            texto = resultado
                .ToString()
                .Normalize(NormalizationForm.FormC)
                .Trim();

            // UNIFICAR SINGULAR E PLURAL
            return texto switch
            {
                "bebida" => "bebidas",
                "tradicional" => "tradicionais",
                "tradicionais" => "tradicionais",
                "gourmet" => "gourmet",
                _ => texto
            };
        }

        // CRIAR PEDIDO
        public async Task Criar(PedidoDTO pedidoDTO, int usuarioId)
        {
            // FORMAS DE PAGAMENTO PERMITIDAS
            var formasPermitidas = new[]
            {
                "Pix",
                "Dinheiro",
                "Cartão de crédito",
                "Cartão de débito"
            };

            if (string.IsNullOrWhiteSpace(pedidoDTO.FormaPagamento) ||
                !formasPermitidas.Contains(
                    pedidoDTO.FormaPagamento,
                    StringComparer.OrdinalIgnoreCase))
            {
                throw new Exception("Forma de pagamento inválida.");
            }

            // VALIDAR SE EXISTEM PRODUTOS OU COMBOS
            if ((pedidoDTO.Itens == null || !pedidoDTO.Itens.Any()) &&
                (pedidoDTO.Combos == null || !pedidoDTO.Combos.Any()))
            {
                throw new Exception(
                    "O pedido precisa ter pelo menos um produto ou combo."
                );
            }

            // VALIDAR ENDEREÇO
            if (string.IsNullOrWhiteSpace(pedidoDTO.CEP) ||
                string.IsNullOrWhiteSpace(pedidoDTO.Logradouro) ||
                string.IsNullOrWhiteSpace(pedidoDTO.Numero) ||
                string.IsNullOrWhiteSpace(pedidoDTO.Bairro) ||
                string.IsNullOrWhiteSpace(pedidoDTO.Cidade) ||
                string.IsNullOrWhiteSpace(pedidoDTO.Estado))
            {
                throw new Exception(
                    "Preencha todos os campos obrigatórios do endereço."
                );
            }

            if (!pedidoDTO.Estado.Equals(
                "Bahia",
                StringComparison.OrdinalIgnoreCase) &&
                !pedidoDTO.Estado.Equals(
                "BA",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception(
                    "Entregamos somente em Salvador e Lauro de Freitas."
                );
            }

            // MONTAR ENDEREÇO COMPLETO
            var enderecoCompleto =
                $"{pedidoDTO.Logradouro}, " +
                $"{pedidoDTO.Numero}, " +
                $"{pedidoDTO.Bairro}, " +
                $"{pedidoDTO.Cidade}, " +
                $"{pedidoDTO.Estado}, " +
                $"{pedidoDTO.CEP}, Brasil";

            // CALCULAR ENTREGA
            var entrega = await _entregaService.CalcularEntrega(
                enderecoCompleto
            );

            // VALIDAR CIDADE INFORMADA
            var cidadesPermitidas = new[]
            {
                "Salvador",
                "Lauro de Freitas"
            };

            if (!cidadesPermitidas.Contains(
                pedidoDTO.Cidade.Trim(),
                StringComparer.OrdinalIgnoreCase))
            {
                throw new Exception(
                    "Entregamos somente em Salvador e Lauro de Freitas."
                );
            }

            if (!pedidoDTO.Cidade.Trim().Equals(
                entrega.Cidade,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception(
                    "A cidade informada não corresponde ao endereço localizado."
                );
            }

            // CRIAR PEDIDO
            var pedido = new Pedido
            {
                usuarioId = usuarioId,
                FormaPagamento = pedidoDTO.FormaPagamento,
                Status = "Pendente",
                DataPedido = DateTime.UtcNow,

                CEP = pedidoDTO.CEP,
                Logradouro = pedidoDTO.Logradouro,
                Numero = pedidoDTO.Numero,
                Bairro = pedidoDTO.Bairro,
                Cidade = entrega.Cidade,
                Estado = "Bahia",
                Complemento = pedidoDTO.Complemento,
                Referencia = pedidoDTO.Referencia,

                DistanciaKm = (decimal)entrega.DistanciaKm,
                TaxaEntrega = entrega.TaxaEntrega,

                ValorTotal = 0
            };

            // PRODUTOS AVULSOS
            foreach (var itemDTO in pedidoDTO.Itens ?? new List<ItemPedidoDTO>())
            {
                if (itemDTO.Quantidade <= 0)
                    throw new Exception(
                        "A quantidade deve ser maior que zero."
                    );

                var lanche = await _lancheRepository.BuscarPorId(
                    itemDTO.LancheId
                );

                if (lanche == null)
                    throw new Exception(
                        $"Lanche com ID {itemDTO.LancheId} não encontrado."
                    );

                if (!lanche.disponivel)
                    throw new Exception(
                        $"O lanche {lanche.nome} não está disponível."
                    );

                pedido.ItensPedido.Add(new ItemPedido
                {
                    LancheId = lanche.Id,
                    Quantidade = itemDTO.Quantidade,
                    PrecoUnitario = lanche.preco
                });

                pedido.ValorTotal +=
                    lanche.preco * itemDTO.Quantidade;
            }

            // COMBOS
            foreach (var comboDTO in pedidoDTO.Combos ?? new List<PedidoComboDTO>())
            {
                if (comboDTO.Quantidade <= 0)
                    throw new Exception(
                        "A quantidade do combo deve ser maior que zero."
                    );

                var combo = await _comboRepository.BuscarPorId(
                    comboDTO.ComboId
                );

                if (combo == null)
                    throw new Exception(
                        $"Combo com ID {comboDTO.ComboId} não encontrado."
                    );

                if (!combo.Disponivel)
                    throw new Exception(
                        $"O combo {combo.Nome} não está disponível."
                    );

                if (comboDTO.Itens == null || !comboDTO.Itens.Any())
                    throw new Exception(
                        $"Selecione os produtos do combo {combo.Nome}."
                    );

                // VALIDAR COMPOSIÇÃO CADASTRADA
                if (combo.Itens == null || !combo.Itens.Any())
                    throw new Exception(
                        $"O combo {combo.Nome} não possui composição cadastrada."
                    );

                // VALIDAR QUANTIDADES
                var quantidadeEsperada =
                    combo.Itens.Sum(i => i.Quantidade);

                var quantidadeSelecionada =
                    comboDTO.Itens.Sum(i => i.Quantidade);

                if (quantidadeEsperada != quantidadeSelecionada)
                    throw new Exception(
                        $"A quantidade de produtos do combo {combo.Nome} está incorreta."
                    );

                var produtosSelecionados =
                    new List<(Lanche Lanche, int Quantidade)>();

                // BUSCAR PRODUTOS SELECIONADOS
                foreach (var itemDTO in comboDTO.Itens)
                {
                    if (itemDTO.Quantidade <= 0)
                        throw new Exception(
                            "A quantidade dos produtos do combo deve ser maior que zero."
                        );

                    var lanche = await _lancheRepository.BuscarPorId(
                        itemDTO.LancheId
                    );

                    if (lanche == null)
                        throw new Exception(
                            $"Lanche com ID {itemDTO.LancheId} não encontrado."
                        );

                    if (!lanche.disponivel)
                        throw new Exception(
                            $"O lanche {lanche.nome} não está disponível."
                        );

                    produtosSelecionados.Add(
                        (lanche, itemDTO.Quantidade)
                    );
                }

                // COMPARAR CATEGORIAS E QUANTIDADES
                var quantidadesEsperadas = combo.Itens
                    .GroupBy(i => NormalizarCategoria(i.Categoria))
                    .ToDictionary(
                        g => g.Key,
                        g => g.Sum(i => i.Quantidade)
                    );

                var quantidadesSelecionadas = produtosSelecionados
                    .GroupBy(p =>
                        NormalizarCategoria(p.Lanche.categoria))
                    .ToDictionary(
                        g => g.Key,
                        g => g.Sum(p => p.Quantidade)
                    );

                var composicaoValida =
                    quantidadesEsperadas.Count == quantidadesSelecionadas.Count &&
                    quantidadesEsperadas.All(regra =>
                        quantidadesSelecionadas.TryGetValue(
                            regra.Key,
                            out var quantidade
                        ) &&
                        quantidade == regra.Value
                    );

                // DIAGNÓSTICO
                Console.WriteLine();
                Console.WriteLine("==================================");
                Console.WriteLine($"VALIDAÇÃO DO COMBO: {combo.Nome}");
                Console.WriteLine($"ID DO COMBO: {combo.Id}");
                Console.WriteLine("COMPOSIÇÃO ESPERADA:");

                foreach (var item in quantidadesEsperadas)
                {
                    Console.WriteLine(
                        $"Categoria: [{item.Key}] | Quantidade: {item.Value}"
                    );
                }

                Console.WriteLine("PRODUTOS SELECIONADOS:");

                foreach (var produto in produtosSelecionados)
                {
                    Console.WriteLine(
                        $"ID: {produto.Lanche.Id} | " +
                        $"Nome: {produto.Lanche.nome} | " +
                        $"Categoria original: [{produto.Lanche.categoria}] | " +
                        $"Categoria normalizada: [{NormalizarCategoria(produto.Lanche.categoria)}] | " +
                        $"Quantidade: {produto.Quantidade}"
                    );
                }

                Console.WriteLine("CATEGORIAS SELECIONADAS AGRUPADAS:");

                foreach (var item in quantidadesSelecionadas)
                {
                    Console.WriteLine(
                        $"Categoria: [{item.Key}] | Quantidade: {item.Value}"
                    );
                }

                Console.WriteLine(
                    $"RESULTADO: {(composicaoValida ? "VÁLIDO" : "INVÁLIDO")}"
                );

                Console.WriteLine("==================================");
                Console.WriteLine();

                // MENSAGEM DETALHADA
                if (!composicaoValida)
                {
                    var esperadas = string.Join(
                        ", ",
                        quantidadesEsperadas.Select(
                            item => $"{item.Key}: {item.Value}"
                        )
                    );

                    var selecionadas = string.Join(
                        ", ",
                        quantidadesSelecionadas.Select(
                            item => $"{item.Key}: {item.Value}"
                        )
                    );

                    var detalhesProdutos = string.Join(
                        " | ",
                        produtosSelecionados.Select(
                            p => $"ID {p.Lanche.Id} - {p.Lanche.nome} - " +
                                 $"Categoria: [{p.Lanche.categoria}] - " +
                                 $"Quantidade: {p.Quantidade}"
                        )
                    );

                    throw new Exception(
                        $"Composição inválida no combo {combo.Nome} (ID {combo.Id}). " +
                        $"Esperado: [{esperadas}]. " +
                        $"Selecionado: [{selecionadas}]. " +
                        $"Produtos: [{detalhesProdutos}]."
                    );
                }

                // CALCULAR PREÇO DO COMBO
                var subtotalProdutos = produtosSelecionados
                    .Sum(p => p.Lanche.preco * p.Quantidade);

                var precoCombo = combo.PrecoFixo ??
                    (subtotalProdutos - combo.Desconto);

                if (precoCombo <= 0)
                    throw new Exception(
                        $"O preço calculado do combo {combo.Nome} é inválido."
                    );

                // REGISTRAR COMBO NO PEDIDO
                var pedidoCombo = new PedidoCombo
                {
                    ComboId = combo.Id,
                    Quantidade = comboDTO.Quantidade,
                    PrecoUnitario = precoCombo
                };

                foreach (var produto in produtosSelecionados)
                {
                    pedidoCombo.Itens.Add(new PedidoComboItem
                    {
                        LancheId = produto.Lanche.Id,
                        Quantidade = produto.Quantidade,
                        PrecoUnitario = produto.Lanche.preco
                    });
                }

                pedido.Combos.Add(pedidoCombo);

                pedido.ValorTotal +=
                    precoCombo * comboDTO.Quantidade;
            }

            // SOMAR TAXA DE ENTREGA
            pedido.ValorTotal += pedido.TaxaEntrega;

            // SALVAR PEDIDO
            await _pedidoRepository.Adicionar(pedido);
        }

        // EXCLUIR PEDIDO
        public async Task Excluir(int id)
        {
            var pedido = await _pedidoRepository.BuscarPorId(id);

            if (pedido == null)
                throw new Exception("Pedido não encontrado.");

            await _pedidoRepository.Excluir(pedido);
        }

        // ATUALIZAR STATUS
        public async Task AtualizarStatus(int id, string status)
        {
            var statusPermitidos = new[]
            {
                "Pendente",
                "Em preparo",
                "Saiu para entrega",
                "Entregue",
                "Finalizado"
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
                throw new Exception("Pedido não encontrado.");

            // PEDIDOS FINALIZADOS NÃO PODEM SER ALTERADOS
            if (pedido.Status == "Finalizado")
                throw new Exception(
                    "Este pedido já foi finalizado e não pode ter seu status alterado."
                );

            var novoStatus = statusPermitidos.First(
                s => s.Equals(status, StringComparison.OrdinalIgnoreCase)
            );

            // SÓ PERMITE FINALIZAR PEDIDOS ENTREGUES
            if (novoStatus == "Finalizado" &&
                pedido.Status != "Entregue")
            {
                throw new Exception(
                    "Somente pedidos entregues podem ser finalizados."
                );
            }

            pedido.Status = novoStatus;

            await _pedidoRepository.Atualizar(pedido);
        }
    }
}
