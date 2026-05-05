using CodeBibliotec.Interfaces;
using CodeBibliotec.Services;
using Microsoft.AspNetCore.Mvc;

namespace CodeBibliotec.Controllers
{

    [Route ("api/[Controllers]")]
    [ApiController]
    public class CategoriaController : ControllerBase
    {
        private ICategoriaService _CategoriaService;

        public CategoriaController(ICategoriaService categoriaService)
        {
            _CategoriaService = categoriaService;
        }

        [HttpGet]
       public async Task<IActionResult> ListarTodasCategoria()
        {
            try
            {
                var categoria = await _CategoriaService.ObterTodasCategoriasAsync();
                return Ok(categoria);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao listar categoria", erro = ex.Message });
            }

        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObterLivroPorId(int id)
        {
            try
            {
                var categoria = await _CategoriaService.ObterCategoriaPorIdAsync(id);
                if (categoria == null)
                    return NotFound(new { mensagem = "Categoria não encontrado" });

                return Ok(categoria);

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao obter o Categoria", erro = ex.Message });
            }
        }
    }
}
