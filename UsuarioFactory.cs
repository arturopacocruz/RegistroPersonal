// Clase base abstracta
public abstract class Usuario
{
    public string Nombre { get; set; }

    public abstract string GetRol();
}

// Clases concretas
public class Voluntario : Usuario
{
    public override string GetRol() => "Voluntario";
}

public class Coordinador : Usuario
{
    public override string GetRol() => "Coordinador";
}

// Fábrica (Factory Method)
public static class CreadorUsuario
{
    public static Usuario Crear(string tipo, string nombre)
    {
        Usuario nuevoUsuario = tipo switch
        {
            "Voluntario" => new Voluntario(),
            "Coordinador" => new Coordinador(),
            _ => throw new ArgumentException("Tipo no válido")
        };

        nuevoUsuario.Nombre = nombre;
        return nuevoUsuario;
    }
}