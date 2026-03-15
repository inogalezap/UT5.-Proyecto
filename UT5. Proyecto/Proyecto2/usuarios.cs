public class Usuarios
{
    //atributos del usuario
    public string nombre {get; set;}
    public int edad {get; set;}

    static bool SesionIniciada = false;
    /// <summary>
    /// Sirve para iniciar sesion
    /// </summary>ón
    public bool iniciosesion(string correo, string usuario, string contraseña)
    {
        if (usuario == "cliente" && contraseña == "cliente1" && correo == "cliente@gmail.com")
        {
            nombre = usuario;
            SesionIniciada = true;
            Console.WriteLine("[INFO] Inicio de sesion exitoso");
            return true;
        }
        Console.WriteLine($"[ERROR] Credenciales no validas");
            return false;
    }
}