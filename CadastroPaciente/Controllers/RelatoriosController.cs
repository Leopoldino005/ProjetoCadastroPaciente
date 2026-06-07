using Microsoft.AspNetCore.Mvc;
using CadastroPaciente.Services;

namespace CadastroPaciente.Controllers
{
    public class RelatoriosController : Controller
    {
        private readonly ConsultasLinq _consultas;

        public RelatoriosController(ConsultasLinq consultas)
        {
            _consultas = consultas;
        }

        public async Task<IActionResult> Index() => View();

        public async Task<IActionResult> ConsultaJoin() => View(await _consultas.ConsultaComDuasClasses());

        public async Task<IActionResult> ConsultaGrupo() => View(await _consultas.ConsultaComGrupo());

        public async Task<IActionResult> ConsultaWhereHaving() => View(await _consultas.ConsultaComWhereEHaving());
    }
}