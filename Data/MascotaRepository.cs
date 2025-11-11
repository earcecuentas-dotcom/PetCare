using System.Collections.Generic;
using PetCare.Models;
using System.Linq;

namespace PetCare.Data
{
	public class MascotaRepository
	{
		private static List<Mascota> mascotas = new List<Mascota>();
		private static int nextId = 1;

		public void AgregarMascota(Mascota m)
		{
			m.Id = nextId++;
			mascotas.Add(m);
		}

		public List<Mascota> ObtenerMascotas()
		{
			// devolver una copia para evitar modificaciones externas directas
			return mascotas.ToList();
		}

		// para pruebas: método que llena datos de ejemplo
		public void Seed()
		{
			if (!mascotas.Any())
			{
				AgregarMascota(new Mascota
				{
					Nombre = "Toby",
					Especie = Especie.Perro,
					Raza = "Labrador",
					Edad = 3,
					NombreDueno = "Carlos Mendez",
					TelefonoDueno = "8876-2354",
					FechaIngreso = System.DateTime.Now.Date.AddDays(-2)
				});
			}
		}
	}
}
