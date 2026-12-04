using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using MetaAhorroMVVM.Models;

namespace MetaAhorroMVVM.ViewModels;
public class AhorroViewModel : INotifyPropertyChanged
{
    private string meta = "", ahorroActual = "", nuevaAportacion = "";
    private string acumulado = "", porcentaje = "", categoria = "", mensaje = "";

    public string Meta { get => meta; set { meta = value; Notificar(); } }
    public string AhorroActual { get => ahorroActual; set { ahorroActual = value; Notificar(); } }
    public string NuevaAportacion { get => nuevaAportacion; set { nuevaAportacion = value; Notificar(); } }
    public string Acumulado { get => acumulado; set { acumulado = value; Notificar(); } }
    public string Porcentaje { get => porcentaje; set { porcentaje = value; Notificar(); } }
    public string Categoria { get => categoria; set { categoria = value; Notificar(); } }
    public string Mensaje { get => mensaje; set { mensaje = value; Notificar(); } }

    public ICommand CalcularCommand { get; }
    public AhorroViewModel()
    {
        CalcularCommand = new Command(Calcular);
    }

    private void Calcular()
    {
        Acumulado = "";
        Porcentaje = "";
        Categoria = "";
        Mensaje = "";

        if (!decimal.TryParse(Meta, out decimal m) || m <= 0)
        {
            Mensaje = "La meta de ahorro debe ser un número mayor que cero.";
            return;
        }
        if (!decimal.TryParse(AhorroActual, out decimal a) || a < 0)
        {
            Mensaje = "El ahorro actual debe ser un número mayor o igual a cero.";
            return;
        }
        if (!decimal.TryParse(NuevaAportacion, out decimal n) || n < 0)
        {
            Mensaje = "La nueva aportación debe ser un número mayor o igual a cero.";
            return;
        }

        var modelo = new AhorroModel { Meta = m, AhorroActual = a, NuevaAportacion = n };
        try
        {
            decimal total = modelo.CalcularAcumulado();
            decimal avance = modelo.CalcularPorcentaje();
            if (avance < 25) Categoria = "Inicial";
            else if (avance < 50) Categoria = "En progreso";
            else if (avance < 100) Categoria = "Avanzado";
            else Categoria = "Meta cumplida";

            Acumulado = "$" + total.ToString("N2");
            Porcentaje = avance.ToString("F2") + " %";
        }
        catch (OverflowException)
        {
            Mensaje = "Las cantidades son demasiado grandes para realizar el cálculo.";
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void Notificar([CallerMemberName] string? propiedad = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propiedad));
    }
}