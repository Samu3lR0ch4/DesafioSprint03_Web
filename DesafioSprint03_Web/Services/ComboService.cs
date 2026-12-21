
using DesafioSprint03_Web.Repositories;
using DesafioSprint03_Web.Models;
using DesafioSprint03_Web.DTOs;

namespace DesafioSprint03_Web.Services
{
    public class ComboService : IComboService
    {
        private readonly IComboRepository _comboRepository;
        private readonly ISupabaseStorageService _storageService;

        public ComboService(
            IComboRepository comboRepository,
            ISupabaseStorageService storageService)
        {
            _comboRepository = comboRepository;
            _storageService = storageService;
        }

      
        public async Task<IEnumerable<Combo>> ListarTodos()
        {
            return await _comboRepository.ListarTodos();
        }

       
        public async Task<Combo?> BuscarPorId(int id)
        {
            var combo = await _comboRepository.BuscarPorId(id);

            if (combo == null)
                throw new Exception("Combo não encontrado.");

            return combo;
        }

        public async Task Criar(ComboDTO comboDTO)
        {
            ValidarCombo(comboDTO);

            string? imagemUrl = null;

            if (comboDTO.Imagem != null)
            {
                imagemUrl = await _storageService.EnviarImagemAsync(
                    comboDTO.Imagem,
                    "combos"
                );
            }

            var combo = new Combo
            {
                Nome = comboDTO.Nome.Trim(),
                Descricao = comboDTO.Descricao?.Trim() ?? string.Empty,
                PrecoFixo = comboDTO.PrecoFixo,
                Desconto = comboDTO.Desconto,
                Disponivel = true,
                ImagemUrl = imagemUrl,
                Itens = comboDTO.Itens.Select(item => new ComboItem
                {
                    Categoria = item.Categoria.Trim(),
                    Quantidade = item.Quantidade
                }).ToList()
            };

            await _comboRepository.Adicionar(combo);
        }

       
        public async Task Atualizar(ComboDTO comboDTO, int id)
        {
            ValidarCombo(comboDTO);

            var combo = await _comboRepository.BuscarPorId(id);

            if (combo == null)
                throw new Exception("Combo não encontrado.");

            combo.Nome = comboDTO.Nome.Trim();
            combo.Descricao = comboDTO.Descricao?.Trim() ?? string.Empty;
            combo.PrecoFixo = comboDTO.PrecoFixo;
            combo.Desconto = comboDTO.Desconto;

            // Só substitui a imagem se uma nova for enviada.
            if (comboDTO.Imagem != null)
            {
                combo.ImagemUrl = await _storageService.EnviarImagemAsync(
                    comboDTO.Imagem,
                    "combos"
                );
            }

            combo.Itens.Clear();

            foreach (var item in comboDTO.Itens)
            {
                combo.Itens.Add(new ComboItem
                {
                    Categoria = item.Categoria.Trim(),
                    Quantidade = item.Quantidade
                });
            }

            await _comboRepository.Atualizar(combo);
        }

        public async Task Remover(int id)
        {
            var combo = await _comboRepository.BuscarPorId(id);

            if (combo == null)
                throw new Exception("Combo não encontrado.");

            await _comboRepository.Excluir(combo);
        }

      
        private static void ValidarCombo(ComboDTO comboDTO)
        {
            if (comboDTO == null)
                throw new Exception("Os dados do combo são obrigatórios.");

            if (string.IsNullOrWhiteSpace(comboDTO.Nome))
                throw new Exception("O nome do combo é obrigatório.");

            if (comboDTO.Nome.Trim().Length > 80)
                throw new Exception("O nome do combo deve ter no máximo 80 caracteres.");

            if (comboDTO.Descricao != null &&
                comboDTO.Descricao.Length > 500)
                throw new Exception("A descrição deve ter no máximo 500 caracteres.");

            if (comboDTO.PrecoFixo.HasValue &&
                comboDTO.PrecoFixo.Value <= 0)
                throw new Exception("O preço fixo deve ser maior que zero.");

            if (comboDTO.Desconto < 0)
                throw new Exception("O desconto não pode ser negativo.");

           
            if (comboDTO.PrecoFixo.HasValue && comboDTO.Desconto > 0)
                throw new Exception("Um combo não pode ter preço fixo e desconto simultaneamente.");

            
            if (!comboDTO.PrecoFixo.HasValue && comboDTO.Desconto <= 0)
                throw new Exception("Informe um preço fixo ou um desconto maior que zero.");

            if (comboDTO.Itens == null || !comboDTO.Itens.Any())
                throw new Exception("O combo precisa ter pelo menos um item.");

            foreach (var item in comboDTO.Itens)
            {
                if (item == null)
                    throw new Exception("Existe um item inválido na composição do combo.");

                if (string.IsNullOrWhiteSpace(item.Categoria))
                    throw new Exception("A categoria do item é obrigatória.");

                if (item.Quantidade <= 0)
                    throw new Exception("A quantidade de cada categoria deve ser maior que zero.");
            }

           
            var categoriasDuplicadas = comboDTO.Itens
                .GroupBy(
                    item => item.Categoria.Trim(),
                    StringComparer.OrdinalIgnoreCase
                )
                .Any(grupo => grupo.Count() > 1);

            if (categoriasDuplicadas)
                throw new Exception("Não é permitido cadastrar a mesma categoria mais de uma vez no combo.");
        }
    }
}
