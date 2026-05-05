using CodeBibliotec.Domains;
using CodeBibliotec.Interfaces;
using CodeBibliotec.Repositories;
using CodeBibliotec.ViewModels;

namespace CodeBibliotec.Services
{
    public class CategoriaService : ICategoriaService
    {

        
        private readonly ICategoriaRepository _categoriaRepository;

        public CategoriaService(ICategoriaRepository categoriaRepository) 
            
        {
            _categoriaRepository = categoriaRepository;
        }

        public async Task<CategoriaResponseDto> CadastrarCategoriaAsync(CategoriaViewModel categoriaViewModel)
        {
            var categoria = new Categorium
            {
                Nome = categoriaViewModel.Nome,
            };

            var response = await _categoriaRepository.CadastrarCategoriaAsync(categoria);

            return MapToCategoriaResponseDto(response);
        }


        private CategoriaResponseDto MapToCategoriaResponseDto(Categorium categoria)
        {
            if (categoria == null)
                return null!;
            return new CategoriaResponseDto
            {
                Id = categoria.Id,
                Nome = categoria.Nome,
            };
        }



        public async Task<CategoriaResponseDto> ObterCategoriaPorIdAsync(int id)
        {
            var categoria = await _categoriaRepository.ObterCategoriaPorIdAsync(id);
            return MapToCategoriaResponseDto(categoria);
        }

        public async Task<List<CategoriaResponseDto>> ObterTodasCategoriasAsync()
        {
            var categoria = await _categoriaRepository.ObterTodasCategoriasAsync();
            return categoria.Select(MapToCategoriaResponseDto).ToList();

           
        }

    }
}
