using Microsoft.Data.SqlClient;
using System.Data;
using DSW1_T2_SalazarHerrera_JosueSantiago.Models;

namespace DSW1_T2_SalazarHerrera_JosueSantiago.Repositories
{
    public class VehiculoRepository : IVehiculoRepository
    {
        private readonly string cadenaConexion;

        public VehiculoRepository(IConfiguration configuration)
        {
            cadenaConexion = configuration.GetConnectionString(
                "DefaultConnection")
                ?? throw new InvalidOperationException(
                    "No se encontró la cadena de conexión.");
        }

        private Vehiculo MapearVehiculo(SqlDataReader reader)
        {
            return new Vehiculo
            {
                Id = Convert.ToInt32(reader["Id"]),
                Placa = reader["Placa"].ToString()!,
                Marca = reader["Marca"].ToString()!,
                Modelo = reader["Modelo"].ToString()!,
                Anio = Convert.ToInt32(reader["Anio"]),
                Precio = Convert.ToDecimal(reader["Precio"]),
                Estado = reader["Estado"].ToString()!
            };
        }

        private IEnumerable<Vehiculo> Consultar(
            string procedimiento,
            params SqlParameter[] parametros)
        {
            List<Vehiculo> vehiculos = new List<Vehiculo>();

            using SqlConnection conexion =
                new SqlConnection(cadenaConexion);

            using SqlCommand cmd =
                new SqlCommand(procedimiento, conexion);

            cmd.CommandType = CommandType.StoredProcedure;

            if (parametros.Length > 0)
                cmd.Parameters.AddRange(parametros);

            conexion.Open();

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                vehiculos.Add(MapearVehiculo(reader));
            }

            return vehiculos;
        }

        private bool Ejecutar(
            string procedimiento,
            params SqlParameter[] parametros)
        {
            using SqlConnection conexion =
                new SqlConnection(cadenaConexion);

            using SqlCommand cmd =
                new SqlCommand(procedimiento, conexion);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddRange(parametros);

            SqlParameter retorno = new SqlParameter(
                "@ReturnValue", SqlDbType.Int);

            retorno.Direction = ParameterDirection.ReturnValue;

            cmd.Parameters.Add(retorno);

            conexion.Open();

            cmd.ExecuteNonQuery();

            return Convert.ToInt32(retorno.Value) > 0;
        }

        private SqlParameter[] ObtenerParametros(
            Vehiculo vehiculo, bool incluirId)
        {
            List<SqlParameter> parametros =
                new List<SqlParameter>();

            if (incluirId)
            {
                parametros.Add(
                    new SqlParameter("@Id", SqlDbType.Int)
                    {
                        Value = vehiculo.Id
                    });
            }

            parametros.Add(
                new SqlParameter("@Placa", SqlDbType.VarChar, 10)
                {
                    Value = vehiculo.Placa
                });

            parametros.Add(
                new SqlParameter("@Marca", SqlDbType.VarChar, 60)
                {
                    Value = vehiculo.Marca
                });

            parametros.Add(
                new SqlParameter("@Modelo", SqlDbType.VarChar, 60)
                {
                    Value = vehiculo.Modelo
                });

            parametros.Add(
                new SqlParameter("@Anio", SqlDbType.Int)
                {
                    Value = vehiculo.Anio
                });

            parametros.Add(
                new SqlParameter("@Precio", SqlDbType.Decimal)
                {
                    Precision = 10,
                    Scale = 2,
                    Value = vehiculo.Precio
                });

            parametros.Add(
                new SqlParameter("@Estado", SqlDbType.VarChar, 20)
                {
                    Value = vehiculo.Estado
                });

            return parametros.ToArray();
        }

        public IEnumerable<Vehiculo> ListarVehiculos()
        {
            return Consultar("dbo.usp_ListarVehiculos");
        }

        public Vehiculo? ObtenerVehiculoPorId(int id)
        {
            return Consultar(
                "dbo.usp_ObtenerVehiculoPorId",
                new SqlParameter("@Id", SqlDbType.Int)
                {
                    Value = id
                }).FirstOrDefault();
        }

        public bool RegistrarVehiculo(Vehiculo vehiculo)
        {
            return Ejecutar(
                "dbo.usp_RegistrarVehiculo",
                ObtenerParametros(vehiculo, false));
        }

        public bool ActualizarVehiculo(Vehiculo vehiculo)
        {
            return Ejecutar(
                "dbo.usp_ActualizarVehiculo",
                ObtenerParametros(vehiculo, true));
        }

        public bool EliminarVehiculo(int id)
        {
            return Ejecutar(
                "dbo.usp_EliminarVehiculo",
                new SqlParameter("@Id", SqlDbType.Int)
                {
                    Value = id
                });
        }

        public IEnumerable<Vehiculo> BuscarVehiculos(
            string? marca, string? modelo)
        {
            return Consultar(
                "dbo.usp_BuscarVehiculos",
                new SqlParameter("@Marca", SqlDbType.VarChar, 60)
                {
                    Value = string.IsNullOrWhiteSpace(marca)
                        ? DBNull.Value : (object)marca.Trim()
                },
                new SqlParameter("@Modelo", SqlDbType.VarChar, 60)
                {
                    Value = string.IsNullOrWhiteSpace(modelo)
                        ? DBNull.Value : (object)modelo.Trim()
                });
        }

        public bool ReservarVehiculo(int id)
        {
            return Ejecutar(
                "dbo.usp_ReservarVehiculo",
                new SqlParameter("@Id", SqlDbType.Int)
                {
                    Value = id
                });
        }

        public bool FinalizarReserva(int id)
        {
            return Ejecutar(
                "dbo.usp_FinalizarReserva",
                new SqlParameter("@Id", SqlDbType.Int)
                {
                    Value = id
                });
        }
    }
}
