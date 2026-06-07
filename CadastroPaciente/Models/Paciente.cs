using System.ComponentModel.DataAnnotations;

namespace CadastroPaciente.Models
{
    public class Paciente
    {
        public int Id
        {
            get; set;
        }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome não pode exceder 100 caracteres.")]
        [Display(Name = "Nome Completo")]
        public string? Nome
        {
            get; set;
        }

        [Required(ErrorMessage = "A data de nascimento é obrigatória.")]
        [DataType(DataType.Date)]
        [Display(Name = "Data de Nascimento")]
        public DateTime DataNascimento
        {
            get; set;
        }

        [Required(ErrorMessage = "O CPF é obrigatório.")]
        [RegularExpression(@"^\d{3}\.\d{3}\.\d{3}-\d{2}$",
            ErrorMessage = "CPF inválido. Use o formato 000.000.000-00")]
        public string? CPF
        {
            get; set;
        }

        [Required(ErrorMessage = "O telefone é obrigatório.")]
        [RegularExpression(@"^\(\d{2}\) \d{4,5}-\d{4}$",
            ErrorMessage = "Telefone inválido. Use (00) 00000-0000")]
        public string? Telefone
        {
            get; set;
        }

        public ICollection<PacienteDoenca> PacienteDoencas { get; set; } = new List<PacienteDoenca>();
    }
}