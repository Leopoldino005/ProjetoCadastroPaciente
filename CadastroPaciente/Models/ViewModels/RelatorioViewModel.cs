namespace CadastroPaciente.Models.ViewModels
{
    public class PacienteDoencaViewModel
    {
        public string NomePaciente
        {
            get; set;
        }
        public string CPF
        {
            get; set;
        }
        public DateTime DataNascimento
        {
            get; set;
        }
        public string NomeDoenca
        {
            get; set;
        }
        public string Descricao
        {
            get; set;
        }
        public string CID
        {
            get; set;
        }
    }

    public class GrupoDoencaViewModel
    {
        public string NomeDoenca
        {
            get; set;
        }
        public int QuantidadePacientes
        {
            get; set;
        }
        public List<string> Pacientes
        {
            get; set;
        }
        public string CIDRepresentativo
        {
            get; set;
        }
    }

    public class RelatorioFiltroViewModel
    {
        public string NomeDoenca
        {
            get; set;
        }
        public int QuantidadePacientes
        {
            get; set;
        }
        public List<string> Pacientes
        {
            get; set;
        }
        public double IdadeMedia
        {
            get; set;
        }
    }
}