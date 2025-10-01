using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MeuProjeto.Models
{
    public class Empresa
    {
        [Key]
        public int Id { get; set; }

        // Razão Social (obrigatório)
        [Required(ErrorMessage = "A Razão Social é obrigatória.")]
        [MaxLength(200)]
        public string RazaoSocial { get; set; }

        // Nome Fantasia (obrigatório)
        [Required(ErrorMessage = "O Nome Fantasia é obrigatório.")]
        [MaxLength(200)]
        public string NomeFantasia { get; set; }

        // CNPJ (obrigatório, único, 14 caracteres - formatado)
        [Required(ErrorMessage = "O CNPJ é obrigatório.")]
        [StringLength(18, MinimumLength = 14, ErrorMessage = "O CNPJ deve ter entre 14 e 18 caracteres (considerando a formatação).")]
        [Column(TypeName = "varchar(18)")] // Garante o tipo/tamanho no BD
        public string CNPJ { get; set; }

        // Inscrição Estadual (opcional)
        [MaxLength(50)]
        public string? InscricaoEstadual { get; set; } // O '?' indica que é opcional/nullable

        // Telefone (obrigatório)
        [Required(ErrorMessage = "O Telefone é obrigatório.")]
        [Phone(ErrorMessage = "Formato de telefone inválido.")]
        [MaxLength(20)]
        public string Telefone { get; set; }

        // E-mail (obrigatório, validar formato)
        [Required(ErrorMessage = "O E-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "Formato de e-mail inválido.")]
        [MaxLength(100)]
        public string Email { get; set; }

        // Cidade (obrigatório)
        [Required(ErrorMessage = "A Cidade é obrigatória.")]
        [MaxLength(100)]
        public string Cidade { get; set; }

        // Estado (UF) (obrigatório)
        [Required(ErrorMessage = "O Estado (UF) é obrigatório.")]
        [StringLength(2, ErrorMessage = "O Estado (UF) deve ter 2 caracteres.")]
        [Column(TypeName = "char(2)")]
        public string EstadoUF { get; set; }

        // CEP (obrigatório)
        [Required(ErrorMessage = "O CEP é obrigatório.")]
        [StringLength(9, MinimumLength = 8, ErrorMessage = "O CEP deve ter 8 a 9 caracteres (considerando o traço).")]
        [Column(TypeName = "varchar(9)")]
        public string CEP { get; set; }

        // Data de Cadastro (gerado automaticamente)
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public DateTime DataCadastro { get; set; } = DateTime.Now;
    }
}