using System.Dynamic;
/// <summary>
/// La clase producto que se puede comprar 
/// </summary>
public class Armas
{

    /// <summary>
    /// Los atributos que tiene un producto
    /// </summary>
    public string nombre {get; set;} 
    public int precio {get; set;}
    

    /// <summary>
    /// El constructor
    /// </summary>
    public Armas (string Nombre, int Precio)
    {
        nombre = Nombre;
        precio = Precio;
        LogInfo($"Se ha creado el arma: {nombre} con el precio {precio}$");
    }
    /// <summary>
    /// mostrar la información del producto
    /// </summary>
public void mostrar()
    {
        Console.WriteLine($"{nombre} - {precio}$");

        LogInfo($"Se mostro el arma: {nombre}");
    }
}