namespace ApiMovilGodzi.Models;

public class Constante
{
    public int IdConstante { get; set; }
    public string CodigoConstante { get; set; } = null!;
    public string Descripcion { get; set; } = null!;
    public string Valor { get; set; } = null!;
    public DateTime ValidoDesde { get; set; }
    public DateTime? ValidoHasta { get; set; }
    public bool? Activo { get; set; }
}
