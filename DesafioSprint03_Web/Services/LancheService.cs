
using DesafioSprint03_Web.DTOs;
using DesafioSprint03_Web.Models;
using DesafioSprint03_Web.Repositories;

namespace DesafioSprint03_Web.Services
{
    public class LancheService : ILancheService
    {
        private readonly ILancheRepository _lancheRepository;
        private readonly ISupabaseStorageService _storageService;

        public LancheService(
            ILancheRepository lancheRepository,
            ISupabaseStorageService storageService)
        {
            _lancheRepository = lancheRepository;
            _storageService = storageService;
        }

        public async Task<IEnumerable<Lanche>> ListarTodos()
        {
            return await _lancheRepository.ListarTodos();
        }

        public async Task Criar(LancheDTO lancheDTO)
        {
            var existente = await _lancheRepository.BuscarPorDados(
                lancheDTO.nome,
                lancheDTO.categoria,
                lancheDTO.descricao
            );

            if (existente != null)
            {
                throw new Exception("Esse produto já está cadastrado.");
            }

            string? imagemUrl = null;

            if (lancheDTO.Imagem != null)
            {
                imagemUrl = await _storageService.EnviarImagemAsync(
                    lancheDTO.Imagem,
                    "lanches"
                );
            }

            var lanche = new Lanche
            {
                nome = lancheDTO.nome,
                descricao = lancheDTO.descricao,
                preco = lancheDTO.preco,
                disponivel = lancheDTO.disponivel,
                categoria = lancheDTO.categoria,
                ImagemUrl = imagemUrl
            };

            await _lancheRepository.Adicionar(lanche);
        }

        public async Task Atualizar(LancheDTO lancheDTO, int id)
        {
            var lanche = await _lancheRepository.BuscarPorId(id);

            if (lanche == null)
            {
                throw new Exception("Lanche não encontrado");
            }

            var existente = await _lancheRepository.BuscarPorDados(
                lancheDTO.nome,
                lancheDTO.categoria,
                lancheDTO.descricao
            );

            if (existente != null && existente.Id != id)
            {
                throw new Exception("Já existe outro produto com esses dados.");
            }

            lanche.nome = lancheDTO.nome;
            lanche.descricao = lancheDTO.descricao;
            lanche.preco = lancheDTO.preco;
            lanche.disponivel = lancheDTO.disponivel;
            lanche.categoria = lancheDTO.categoria;

            
            if (lancheDTO.Imagem != null)
            {
                lanche.ImagemUrl = await _storageService.EnviarImagemAsync(
                    lancheDTO.Imagem,
                    "lanches"
                );
            }

            await _lancheRepository.Atulizar(lanche);
        }

        public async Task Remover(int id)
        {
            var lanche = await _lancheRepository.BuscarPorId(id);

            if (lanche == null)
            {
                throw new Exception("Lanche não encontrado");
            }

            await _lancheRepository.Remover(lanche);
        }
    }
}
