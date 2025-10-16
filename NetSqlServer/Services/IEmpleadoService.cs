using NetSqlServer.Models;

namespace NetSqlServer.Services
{
    public interface IEmpleadoService
    {
        Task<List<Empleado>> ObtenerTodosAsync();
        Task<Empleado> ObtenerPorIdAsync(int id);
        Task CrearAsync(Empleado empleado);
        Task ActualizarAsync(Empleado empleado);
        Task EliminarAsync(int id);
        Task<bool> ExisteEmpleadoAsync(int id);
    }
}
