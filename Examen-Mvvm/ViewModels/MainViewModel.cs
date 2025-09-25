using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Globalization;

namespace Examen_Mvvm.ViewModels;

public partial class MainViewModel : ObservableObject
{
    
    [ObservableProperty] private string? producto1Text;
    [ObservableProperty] private string? producto2Text;
    [ObservableProperty] private string? producto3Text;

   
    [ObservableProperty] private decimal subtotal;
    [ObservableProperty] private decimal descuentoPorcentaje;  // 0, 10, 20, 30
    [ObservableProperty] private decimal total;

    
    [ObservableProperty] private string? mensajeError;

   
    public string DescuentoPorcentajeTexto => $"{DescuentoPorcentaje:0}%";
    partial void OnDescuentoPorcentajeChanged(decimal value)
        => OnPropertyChanged(nameof(DescuentoPorcentajeTexto));

    // ======= COMANDOS =======

    [RelayCommand]
    private void Calcular()
    {
        MensajeError = null;

        
        if (!TryParseOrZero(Producto1Text, out var p1) ||
            !TryParseOrZero(Producto2Text, out var p2) ||
            !TryParseOrZero(Producto3Text, out var p3))
        {
            MensajeError = "Ingrese solo números válidos (use punto o coma como separador decimal).";
            ResetResultados();
            return;
        }

       
        if (p1 < 0 || p2 < 0 || p3 < 0)
        {
            MensajeError = "Los valores no pueden ser negativos.";
            ResetResultados();
            return;
        }

        Subtotal = Math.Round(p1 + p2 + p3, 2, MidpointRounding.AwayFromZero);
        DescuentoPorcentaje = CalcularPorcentaje(Subtotal);

        var descuentoMonto = Math.Round(Subtotal * (DescuentoPorcentaje / 100m), 2, MidpointRounding.AwayFromZero);
        Total = Math.Round(Subtotal - descuentoMonto, 2, MidpointRounding.AwayFromZero);
    }

    [RelayCommand]
    private void Limpiar()
    {
        Producto1Text = string.Empty;
        Producto2Text = string.Empty;
        Producto3Text = string.Empty;
        MensajeError = null;
        ResetResultados();
    }

    // ======= LÓGICA DE NEGOCIO =======

    private static decimal CalcularPorcentaje(decimal subtotal)
    {
        // Rangos según enunciado (INCLUYENDO límites con dos decimales)
        if (subtotal >= 0m && subtotal <= 999.99m) return 0m;
        if (subtotal >= 1000m && subtotal <= 4999.99m) return 10m;
        if (subtotal >= 5000m && subtotal <= 9999.99m) return 20m;
        if (subtotal >= 10000m && subtotal <= 19999.99m) return 30m;
        // De 20,000.00 en adelante: No aplica descuento
        return 0m;
    }

    private static bool TryParseOrZero(string? text, out decimal value)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            value = 0m;
            return true;
        }

        var styles = NumberStyles.Number;
        
        if (decimal.TryParse(text, styles, CultureInfo.GetCultureInfo("es-HN"), out value))
            return true;
        if (decimal.TryParse(text, styles, CultureInfo.InvariantCulture, out value))
            return true;

        value = 0m;
        return false;
    }

    private void ResetResultados()
    {
        Subtotal = 0m;
        DescuentoPorcentaje = 0m;
        Total = 0m;
    }
}
