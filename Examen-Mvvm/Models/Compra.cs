namespace Examen_Mvvm.Models;

public class Compra
{
    public decimal Producto1 { get; set; }
    public decimal Producto2 { get; set; }
    public decimal Producto3 { get; set; }
    public decimal Subtotal => Producto1 + Producto2 + Producto3;
}
