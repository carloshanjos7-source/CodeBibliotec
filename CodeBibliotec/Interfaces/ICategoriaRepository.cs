using CodeBibliotec.Domains;

namespace CodeBibliotec.Interfaces
{
    public interface ICategoriaRepository
    {
        Task<Categorium> CadastraCategoriaAsync(Categorium categorium);
        Task<Categorium> ObterCategoriaPorIdAsync(int id);
        Task<Categorium> ObterTodasCategoriaAsync();
        Task<bool> AtualizarCategoriaAsync(int id, Categorium categorium);
        Task<bool> DeletarCategoriaAsync(int id);
        Task<IEnumerable<Categorium>> ObterTodasCategoriasAsync();
        Task<Categorium> CadastrarCategoriaAsync(Categorium categoria);
    }
}
