using Microsoft.AspNetCore.Mvc;
using PetCare.Data;
using PetCare.Models;
using System;

namespace PetCare.Controllers
{
	public class MascotaController : Controller
	{
		private readonly MascotaRepository _repo;

		public MascotaController()
		{
			_repo = new MascotaRepository();
			_repo.Seed(); // opcional: datos iniciales
		}

		// GET: /Mascota/
		public IActionResult Index()
		{
			var lista = _repo.ObtenerMascotas();
			return View(lista);
		}

		// GET: /Mascota/Registrar
		public IActionResult Registrar()
		{
			ViewBag.Especies = Enum.GetValues(typeof(Especie));
			return View(new Mascota { FechaIngreso = DateTime.Now.Date });
		}

		// POST: /Mascota/Guardar
		[HttpPost]
		[ValidateAntiForgeryToken]
		public IActionResult Guardar(Mascota mascota)
		{
			if (!ModelState.IsValid)
			{
				ViewBag.Especies = Enum.GetValues(typeof(Especie));
				return View("Registrar", mascota);
			}

			_repo.AgregarMascota(mascota);
			TempData["Success"] = "Mascota registrada correctamente.";
			return RedirectToAction("Index");
		}
	}
}
