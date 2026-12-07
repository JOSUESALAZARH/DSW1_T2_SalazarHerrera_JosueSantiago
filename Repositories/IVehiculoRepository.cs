using DSW1_T2_SalazarHerrera_JosueSantiago.Models;

namespace DSW1_T2_SalazarHerrera_JosueSantiago.Repositories
{
    public interface IVehiculoRepository
    {
        IEnumerable<Vehiculo> ListarVehiculos();

        Vehiculo? ObtenerVehiculoPorId(int id);

        bool RegistrarVehiculo(Vehiculo vehiculo);

        bool ActualizarVehiculo(Vehiculo vehiculo);

        bool EliminarVehiculo(int id);

        IEnumerable<Vehiculo> BuscarVehiculos(
            string? marca, string? modelo);

        bool ReservarVehiculo(int id);

        bool FinalizarReserva(int id);
    }
}
