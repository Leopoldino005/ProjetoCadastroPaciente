using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CadastroPaciente.Models;

namespace CadastroPaciente.Controllers
{
    public class DiagnosticoController : Controller
    {
        private readonly CadastroPacienteContext _context;

        public DiagnosticoController(CadastroPacienteContext context)
        {
            _context = context;
        }

        // GET: Diagnostico/Index
        public IActionResult Index()
        {
            // Criamos listas suspensas (SelectLists) para o usuário escolher na tela
            // O primeiro parâmetro é a lista, o segundo é o valor (ID) e o terceiro é o texto (Nome)
            ViewBag.Pacientes = new SelectList(_context.Pacientes.OrderBy(p => p.Nome), "Id", "Nome");
            ViewBag.Doencas = new SelectList(_context.Doencas.OrderBy(d => d.Nome), "Id", "Nome");

            return View();
        }

        // POST: Diagnostico/Index
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(int pacienteId, int doencaId)
        {
            var existe = await _context.PacienteDoencas
                .AnyAsync(pd => pd.PacienteId == pacienteId && pd.DoencaId == doencaId);

            if (existe)
            {
                // Retorna erro estruturado para o Javascript ler
                return Json(new
                {
                    success = false,
                    message = "Este paciente já possui este diagnóstico registrado."
                });
            }

            var novoVinculo = new PacienteDoenca
            {
                PacienteId = pacienteId,
                DoencaId = doencaId
            };

            _context.PacienteDoencas.Add(novoVinculo);
            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = "Vínculo registrado com sucesso!"
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Desvincular(string cpf, string cid)
        {
            // A ViewModel original não traz o ID do Paciente, então buscamos pelo CPF e CID que aparecem na tela
            var paciente = await _context.Pacientes.FirstOrDefaultAsync(p => p.CPF == cpf);
            var doenca = await _context.Doencas.FirstOrDefaultAsync(d => d.CID == cid);

            if (paciente == null || doenca == null)
                return Json(new
                {
                    success = false,
                    message = "Dados não encontrados para desvinculação."
                });

            var vinculo = await _context.PacienteDoencas
                .FirstOrDefaultAsync(pd => pd.PacienteId == paciente.Id && pd.DoencaId == doenca.Id);

            if (vinculo != null)
            {
                _context.PacienteDoencas.Remove(vinculo);
                await _context.SaveChangesAsync();
                return Json(new
                {
                    success = true,
                    message = "Vínculo clínico removido com sucesso."
                });
            }

            return Json(new
            {
                success = false,
                message = "Este diagnóstico não está mais ativo para o paciente."
            });
        }
    }
}