using System.ComponentModel.DataAnnotations;

namespace Atividade6_CadastroMB.Models
{
    public class Aluno
    {
        [Required(ErrorMessage = "O preenchimento da matrícula é obrigatório.")]
        [Display(Name = "Matrícula")]
        public string Matricula { get; set; }

        [Required(ErrorMessage = "O nome do aluno é obrigatório.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres.")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "Digite um endereço de e-mail válido.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "A seleção do curso é obrigatória.")]
        public string Curso { get; set; }
    }
}