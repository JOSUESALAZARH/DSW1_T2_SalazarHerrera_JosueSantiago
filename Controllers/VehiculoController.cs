using Microsoft.AspNetCore.Mvc;
using DSW1_T2_SalazarHerrera_JosueSantiago.Models;
using DSW1_T2_SalazarHerrera_JosueSantiago.Services;

namespace DSW1_T2_SalazarHerrera_JosueSantiago.Controllers
{
    public class VehiculoController : Controller
    {
        private readonly IVehiculoService vehiculoService;

        public VehiculoController(IVehiculoService vehiculoService)
        {
            this.vehiculoService = vehiculoService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(vehiculoService.ListarVehiculos());
        }

        [HttpGet]
        public IActionResult Buscar(string? marca, string? modelo)
        {
            ViewBag.Marca = marca;
            ViewBag.Modelo = modelo;

            return View("Index",
                vehiculoService.BuscarVehiculos(marca, modelo));
        }

        [HttpGet]
        public IActionResult Detalle(int id)
        {
            Vehiculo? vehiculo =
                vehiculoService.ObtenerVehiculoPorId(id);

            if (vehiculo == null)
                return NotFound();

            return View(vehiculo);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(Vehiculo vehiculo)
        {
            if (!ModelState.IsValid)
                return View(vehiculo);

            if (vehiculoService.RegistrarVehiculo(vehiculo))
            {
                TempData["Mensaje"] =
                    "Vehículo registrado correctamente.";

                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("",
                "No se pudo registrar el vehículo.");

            return View(vehiculo);
        }

        [HttpGet]
        public IActionResult Editar(int id)
        {
            Vehiculo? vehiculo =
                vehiculoService.ObtenerVehiculoPorId(id);

            if (vehiculo == null)
                return NotFound();

            return View(vehiculo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(Vehiculo vehiculo)
        {
            if (!ModelState.IsValid)
                return View(vehiculo);

            if (vehiculoService.ActualizarVehiculo(vehiculo))
            {
                TempData["Mensaje"] =
                    "Vehículo actualizado correctamente.";

                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("",
                "No se pudo actualizar el vehículo.");

            return View(vehiculo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Eliminar(int id)
        {
            if (vehiculoService.EliminarVehiculo(id))
            {
                TempData["Mensaje"] =
                    "Vehículo eliminado correctamente.";
            }
            else
            {
                TempData["Error"] =
                    "No se pudo eliminar el vehículo.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Reservar(int id)
        {
            if (vehiculoService.ReservarVehiculo(id))
            {
                TempData["Mensaje"] =
                    "Vehículo reservado correctamente.";
            }
            else
            {
                TempData["Error"] =
                    "El vehículo no está disponible para reservar.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult FinalizarReserva(int id)
        {
            if (vehiculoService.FinalizarReserva(id))
            {
                TempData["Mensaje"] =
                    "Reserva finalizada correctamente.";
            }
            else
            {
                TempData["Error"] =
                    "No se pudo finalizar la reserva.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
