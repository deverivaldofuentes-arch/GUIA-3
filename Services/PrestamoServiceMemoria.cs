using BibliotecaPrestamos.Models;

namespace BibliotecaPrestamos.Services;

public class PrestamoServiceMemoria : IPrestamoService
{
    private readonly List<Prestamo> _prestamos = new();
    private int _siguienteId = 1;
    private readonly object _candado = new();

    public IReadOnlyList<Prestamo> ObtenerTodos(string? busqueda = null)
    {
        lock (_candado)
        {
            IEnumerable<Prestamo> consulta = _prestamos;

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                consulta = consulta.Where(p =>
                    p.TituloLibro.Contains(busqueda.Trim(), StringComparison.OrdinalIgnoreCase));
            }

            return consulta
                .OrderByDescending(p => p.Id)
                .Select(p => new Prestamo
                {
                    Id = p.Id,
                    CodigoLector = p.CodigoLector,
                    NombreLector = p.NombreLector,
                    TipoLector = p.TipoLector,
                    TituloLibro = p.TituloLibro,
                    CodigoEjemplar = p.CodigoEjemplar,
                    FechaPrestamo = p.FechaPrestamo,
                    FechaDevolucion = p.FechaDevolucion
                })
                .ToList();
        }
    }

    public void Agregar(Prestamo prestamo)
    {
        lock (_candado)
        {
            prestamo.Id = _siguienteId++;
            _prestamos.Add(new Prestamo
            {
                Id = prestamo.Id,
                CodigoLector = prestamo.CodigoLector.Trim(),
                NombreLector = prestamo.NombreLector.Trim(),
                TipoLector = prestamo.TipoLector,
                TituloLibro = prestamo.TituloLibro.Trim(),
                CodigoEjemplar = prestamo.CodigoEjemplar.Trim().ToUpperInvariant(),
                FechaPrestamo = prestamo.FechaPrestamo?.Date,
                FechaDevolucion = prestamo.FechaDevolucion?.Date
            });
        }
    }

    public int ContarVencidos()
    {
        lock (_candado)
        {
            return _prestamos.Count(p =>
                p.FechaDevolucion.HasValue &&
                p.FechaDevolucion.Value.Date < DateTime.Today);
        }
    }
}
