using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CadastroPaciente.Models
{
    public class PacienteDoenca
    {
        [Required]
        public int PacienteId
        {
            get; set;
        }

        [ForeignKey("PacienteId")]
        public Paciente Paciente
        {
            get; set;
        }

        [Required]
        public int DoencaId
        {
            get; set;
        }

        [ForeignKey("DoencaId")]
        public Doenca Doenca
        {
            get; set;
        }
    }
}