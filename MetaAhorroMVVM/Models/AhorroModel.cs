namespace MetaAhorroMVVM.Models;
public class AhorroModel
{
    public decimal Meta { get; set; }
    public decimal AhorroActual { get; set; }
    public decimal NuevaAportacion { get; set; }

    public decimal CalcularAcumulado()
    {
        return AhorroActual + NuevaAportacion;
    }

    public decimal CalcularPorcentaje()
    {
        return (CalcularAcumulado() / Meta) * 100;
    }
}