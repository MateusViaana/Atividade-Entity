using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BancoDados.Models;

[Table("produtos")]
public class Produto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome é obrigatório")]
    [StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O preço é obrigatório")]
    [Range(0.01, 999999)]
    public decimal Preco { get; set; }

    [Required]
    [Range(0, int.MaxValue)]
    public int Quantidade { get; set; } = 0;
}