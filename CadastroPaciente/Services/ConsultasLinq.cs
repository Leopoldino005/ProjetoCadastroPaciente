using Microsoft.EntityFrameworkCore;
using CadastroPaciente.Models.ViewModels;

namespace CadastroPaciente.Services
{
    public class ConsultasLinq
    {
        private readonly CadastroPacienteContext _context;

        public ConsultasLinq(CadastroPacienteContext context)
        {
            _context = context;
        }

        // 1. Consulta com dados das duas classes (JOIN via tabela intermediária)
        public async Task<List<PacienteDoencaViewModel>> ConsultaComDuasClasses()
        {
            return await _context.Pacientes
                .Include(p => p.PacienteDoencas)
                    .ThenInclude(pd => pd.Doenca)
                .SelectMany(p => p.PacienteDoencas, (p, pd) => new PacienteDoencaViewModel
                {
                    NomePaciente = p.Nome ?? "Sem Nome",
                    CPF = p.CPF ?? "N/A",
                    DataNascimento = p.DataNascimento,
                    NomeDoenca = pd.Doenca.Nome ?? "Sem Nome",
                    Descricao = pd.Doenca.Descricao ?? "N/A",
                    CID = pd.Doenca.CID ?? "N/A"
                }).ToListAsync();
        }

        // 2. Consulta usando funções de grupo (GROUP BY)
        public async Task<List<GrupoDoencaViewModel>> ConsultaComGrupo()
        {
            // Buscamos os dados necessários do banco primeiro
            var dados = await _context.PacienteDoencas
                .Include(pd => pd.Paciente)
                .Include(pd => pd.Doenca)
                .Select(pd => new
                {
                    NomeDoenca = pd.Doenca.Nome,
                    CID = pd.Doenca.CID,
                    NomePaciente = pd.Paciente.Nome
                })
                .ToListAsync();

            // Agrupamos em memória para evitar erros de tradução do EF Core
            return dados
                .GroupBy(d => d.NomeDoenca)
                .Select(g => new GrupoDoencaViewModel
                {
                    NomeDoenca = g.Key ?? "Sem Nome",
                    QuantidadePacientes = g.Count(),
                    Pacientes = g.Select(x => x.NomePaciente).Where(n => n != null).ToList()!,
                    CIDRepresentativo = g.FirstOrDefault()?.CID ?? "N/A"
                }).ToList();
        }

        // 3. Consulta com filtro (WHERE) e filtro do grupo (HAVING)
        public async Task<List<RelatorioFiltroViewModel>> ConsultaComWhereEHaving()
        {
            int anoLimite = 1980;

            // Filtramos e buscamos do banco
            var dados = await _context.PacienteDoencas
                .Include(pd => pd.Paciente)
                .Include(pd => pd.Doenca)
                .Where(pd => pd.Paciente.DataNascimento.Year >= anoLimite)
                .Select(pd => new
                {
                    NomeDoenca = pd.Doenca.Nome,
                    NomePaciente = pd.Paciente.Nome,
                    AnoNascimento = pd.Paciente.DataNascimento.Year
                })
                .ToListAsync();

            // Agrupamos e aplicamos a condição do HAVING (Where pós-agrupamento)
            return dados
                .GroupBy(d => d.NomeDoenca)
                .Where(g => g.Count() > 0)
                .Select(g => new RelatorioFiltroViewModel
                {
                    NomeDoenca = g.Key ?? "Sem Nome",
                    QuantidadePacientes = g.Count(),
                    Pacientes = g.Select(x => x.NomePaciente).Where(n => n != null).ToList()!,
                    IdadeMedia = g.Average(x => DateTime.Now.Year - x.AnoNascimento)
                }).ToList();
        }
    }
}