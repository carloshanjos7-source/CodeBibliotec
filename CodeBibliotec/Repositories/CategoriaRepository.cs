using CodeBibliotec.Context;
using CodeBibliotec.Domains;
using CodeBibliotec.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CodeBibliotec.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {
        
        private readonly BibliotecContext _context;

        public CategoriaRepository(BibliotecContext context)
        {
            _context = context;
        }

        public Task<bool> AtualizarCategoriaAsync(int id, Categorium categorium)
        {
            throw new NotImplementedException();
        }

        public async Task<Categorium> CadastraCategoriaAsync(Categorium categorium)
        {

          
               
            _context.Categoria.Add(categorium);

            await _context.SaveChangesAsync();

            return categorium;


        }

        public Task<Categorium> CadastrarCategoriaAsync(Categorium categoria)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeletarCategoriaAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<Categorium> ObterCategoriaPorIdAsync(int id)
        {
           return await _context.Categoria.Include(c => c.IdLivros).FirstOrDefaultAsync(c => c.Id == id);
        }  
        

        public async Task<List<Categorium>> ObterTodasCategoriaAsync()
        {
                return await _context.Categoria
                    .Include(c => c.IdLivros)
                    .ToListAsync();
            
        }

        public Task<IEnumerable<Categorium>> ObterTodasCategoriasAsync()
        {
            throw new NotImplementedException();
        }

        Task<Categorium> ICategoriaRepository.ObterTodasCategoriaAsync()
        {
            throw new NotImplementedException();
        }
    }
}
