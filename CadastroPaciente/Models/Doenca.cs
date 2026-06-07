using System.ComponentModel.DataAnnotations;

namespace CadastroPaciente.Models
{
    public class Doenca
    {
        public int Id
        {
            get; set;
        }

        [Required(ErrorMessage = "O nome da patologia é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome não pode exceder 100 caracteres.")]
        [Display(Name = "Nome da Patologia")]
        public string? Nome
        {
            get; set;
        }

        [Required(ErrorMessage = "A descrição clínica é obrigatória.")]
        [StringLength(2000, ErrorMessage = "A descrição não pode exceder 2000 caracteres.")]
        [Display(Name = "Descrição Clínica")]
        public string? Descricao
        {
            get; set;
        }

        [Required(ErrorMessage = "O código CID é obrigatório.")]
        [StringLength(10, ErrorMessage = "O CID não pode exceder 10 caracteres.")]
        [Display(Name = "Código CID")]
        public string? CID
        {
            get; set;
        }

        public ICollection<PacienteDoenca> PacienteDoencas { get; set; } = new List<PacienteDoenca>();
    }
}