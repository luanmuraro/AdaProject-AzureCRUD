using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Produto")] 
public class Produto
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string? Nome { get; set; } // <-- Adicione a interrogação aqui
}