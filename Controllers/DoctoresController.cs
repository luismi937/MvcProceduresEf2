using Microsoft.AspNetCore.Mvc;
using MvcProceduresEF.Models;
using MvcProceduresEF.Repositories;

namespace MvcProceduresEF.Controllers
{
    public class DoctoresController : Controller
    {
        private RepositoryDoctores repo;

        public DoctoresController(RepositoryDoctores repo)
        {
            this.repo = repo;
        }

        // OBTENER: Doctores/IncrementarSalario
        public async Task<IActionResult> IncrementarSalario()
        {
            List<string> especialidades = await this.repo.GetEspecialidadesAsync();
            ViewData["Especialidades"] = especialidades;
            return View();
        }

        // ENVIAR: Doctores/IncrementarSalarioProcedure
        [HttpPost]
        public async Task<IActionResult> IncrementarSalarioProcedure(string especialidad, int incremento)
        {
            if (!string.IsNullOrEmpty(especialidad) && incremento > 0)
            {
                await this.repo.UpdateSalarioProcedureAsync(especialidad, incremento);
                List<Doctor> doctores = await this.repo.GetDoctoresByEspecialidadAsync(especialidad);

                ViewData["Mensaje"] = $"Salario incrementado mediante Stored Procedure";
                ViewData["Especialidad"] = especialidad;
                ViewData["Incremento"] = incremento;

                return View("DoctoresActualizados", doctores);
            }

            return RedirectToAction("IncrementarSalario");
        }

        // ENVIAR: Doctores/IncrementarSalarioEF
        [HttpPost]
        public async Task<IActionResult> IncrementarSalarioEF(string especialidad, int incremento)
        {
            if (!string.IsNullOrEmpty(especialidad) && incremento > 0)
            {
                await this.repo.UpdateSalarioEntityFrameworkAsync(especialidad, incremento);
                List<Doctor> doctores = await this.repo.GetDoctoresByEspecialidadAsync(especialidad);

                ViewData["Mensaje"] = $"Salario incrementado mediante Entity Framework";
                ViewData["Especialidad"] = especialidad;
                ViewData["Incremento"] = incremento;

                return View("DoctoresActualizados", doctores);
            }

            return RedirectToAction("IncrementarSalario");
        }
    }
}