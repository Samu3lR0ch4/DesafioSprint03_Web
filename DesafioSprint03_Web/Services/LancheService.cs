
using DesafioSprint03_Web.DTOs;
using DesafioSprint03_Web.Models;
using DesafioSprint03_Web.Repositories;

namespace DesafioSprint03_Web.Services
{
    public class LancheService : ILancheService
    {
        private readonly ILancheRepository _lancheRepository;

        public LancheService(ILancheRepository lancheRepository)
        {
            _lancheRepository = lancheRepository;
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

            var lanche = new Lanche
            {
                nome = lancheDTO.nome,
                descricao = lancheDTO.descricao,
                preco = lancheDTO.preco,
                disponivel = lancheDTO.disponivel,
                categoria = lancheDTO.categoria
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
