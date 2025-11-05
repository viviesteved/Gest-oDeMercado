using System.ComponentModel.DataAnnotations;

namespace GestãoDeMercado.Models
{
    public class Fornecedor
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do fornecedor é obrigatório.")]
        [StringLength(100)]
        public string Nome { get; set; }

        [Required(ErrorMessage = "O telefone é obrigatório.")]
        [Phone(ErrorMessage = "Informe um número de telefone válido.")]
        [StringLength(20)]
        public string Telefone { get; set; }

        public ICollection<Produto>? Produtos { get; set; }
    }
}

