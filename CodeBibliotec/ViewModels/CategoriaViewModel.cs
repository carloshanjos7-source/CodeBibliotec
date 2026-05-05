using System.ComponentModel.DataAnnotations;

namespace CodeBibliotec.ViewModels
{
    public class CategoriaViewModel
    {
        [Required (ErrorMessage = "O nome da categoria é obrigatorio")]
        [StringLength (50, ErrorMessage = "O nome da categoria não pode exceder 50")]
      public string Nome { get; set; }
    }
}
