using Microsoft.AspNetCore.Mvc;
using MvcProceduresEF.Models;
using MvcProceduresEF.Repositories;

namespace MvcProceduresEF.Controllers
{
    public class EnfermosController : Controller
    {
        private RepositoryEnfermos repo;

        public EnfermosController(RepositoryEnfermos repo)
        {
            this.repo = repo;
        }

        public async Task<IActionResult> IndexAsync()
        {
            List<Enfermo> enfermos = await this.repo.GetEnfermosAsync();

            return View(enfermos);
        }
        public async Task<IActionResult> DetailsAsync(string id)
        {
            Enfermo enfermo = await this.repo.FindEnfermoAsync(id);
            return View(enfermo);
        }
        public async Task<IActionResult> DeleteAsync(string id)
        {
            await this.repo.DeleteEnfermoAsync(id);
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> DeleteRaw(string id)
        {
            await this.repo.DeleteEnfermoRawAsync(id);
            return RedirectToAction("Index");
        }
        // OBTENER: Enfermos/Create
        public IActionResult Create()
        {
            return View();
        }

        // ENVIAR: Enfermos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Apellido,Direccion,FechaNacimiento,Genero,Nss")] Enfermo enfermo)
        {
            if (ModelState.IsValid)
            {
                string inscripcionGenerada = await this.repo.InsertEnfermoAsync(enfermo);
                return RedirectToAction(nameof(Index));
            }
            return View(enfermo);
        }
    }
}