using BibliotecaPrestamos.Models;

namespace BibliotecaPrestamos.Services;

public interface IPrestamoService
{
    IReadOnlyList<Prestamo> ObtenerTodos(string? busqueda = null);
    void Agregar(Prestamo prestamo);
    int ContarVencidos();
}
