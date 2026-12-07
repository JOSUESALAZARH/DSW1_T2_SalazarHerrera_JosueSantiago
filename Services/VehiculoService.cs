using System.ComponentModel.DataAnnotations;
using DSW1_T2_SalazarHerrera_JosueSantiago.Models;
using DSW1_T2_SalazarHerrera_JosueSantiago.Repositories;

namespace DSW1_T2_SalazarHerrera_JosueSantiago.Services
{
    public class VehiculoService : IVehiculoService
    {
        private readonly IVehiculoRepository vehiculoRepository;

        public VehiculoService(
            IVehiculoRepository vehiculoRepository)
        {
            this.vehiculoRepository = vehiculoRepository;
        }

        private bool ValidarVehiculo(Vehiculo vehiculo)
        {
            return Validator.TryValidateObject(
                vehiculo,
                new ValidationContext(vehiculo),
                new List<ValidationResult>(),
                true);
        }

        public IEnumerable<Vehiculo> ListarVehiculos()
        {
            return vehiculoRepository.ListarVehiculos();
        }

        public Vehiculo? ObtenerVehiculoPorId(int id)
        {
            if (id <= 0)
                return null;

            return vehiculoRepository.ObtenerVehiculoPorId(id);
        }

        public bool RegistrarVehiculo(Vehiculo vehiculo)
        {
            if (!ValidarVehiculo(vehiculo))
                return false;

            return vehiculoRepository.RegistrarVehiculo(vehiculo);
        }

        public bool ActualizarVehiculo(Vehiculo vehiculo)
        {
            if (vehiculo.Id <= 0 || !ValidarVehiculo(vehiculo))
                return false;

            return vehiculoRepository.ActualizarVehiculo(vehiculo);
        }

        public bool EliminarVehiculo(int id)
        {
            if (id <= 0)
                return false;

            return vehiculoRepository.EliminarVehiculo(id);
        }

        public IEnumerable<Vehiculo> BuscarVehiculos(
            string? marca, string? modelo)
        {
            marca = marca?.Trim();
            modelo = modelo?.Trim();

            if (marca?.Length > 60 || modelo?.Length > 60)
                return Enumerable.Empty<Vehiculo>();

            return vehiculoRepository.BuscarVehiculos(marca, modelo);
        }

        public bool ReservarVehiculo(int id)
        {
            if (id <= 0)
                return false;

            Vehiculo? vehiculo =
                vehiculoRepository.ObtenerVehiculoPorId(id);

            if (vehiculo == null ||
                vehiculo.Estado != "Disponible")
            {
                return false;
            }

            return vehiculoRepository.ReservarVehiculo(id);
        }

        public bool FinalizarReserva(int id)
        {
            if (id <= 0)
                return false;

            Vehiculo? vehiculo =
                vehiculoRepository.ObtenerVehiculoPorId(id);

            if (vehiculo == null ||
                vehiculo.Estado != "Reservado")
            {
                return false;
            }

            return vehiculoRepository.FinalizarReserva(id);
        }
    }
}
