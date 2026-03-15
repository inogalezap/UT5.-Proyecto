using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.Arm;
using System.Security.Principal;


/// <summary>
/// La calse del carrito de la compra
/// </summary>
public class Carrito
{
    public static int totalarmas;
    public static int totalcarrito;
    /// <summary>
    /// Lista de productos de la compra
    /// </summary>
    public List<Ropa> ropa = new List<Ropa>();
    public List<Armas> armas = new List<Armas>();
    

    public int calculartotal()
    {
        int total = 0;
        foreach (Armas a in armas)
        {
            total += a.precio;
        }
        foreach (Ropa r in ropa)
        {
            total += r.precio;
        }

        longInfo($"Se calculo el total del carrito: {total}$");
        return total;
    }
    public int verproductos()
    {
        int total = 0;
        foreach (Armas a in armas)
        {
            total += a.precio;
        }
        foreach (Ropa r in ropa)
        {
            total += r.precio;
        }
        LogInfo($"se consulto el total del carrito: {total}$");
        return total;
    }
 
}