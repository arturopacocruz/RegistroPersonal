using Microsoft.Data.SqlClient;

public sealed class DatabaseConnection
{
    private static DatabaseConnection _instance;

    private readonly string _connectionString =
        "Server=localhost;Database=OngDB;Integrated Security=True;TrustServerCertificate=True;";

    public SqlConnection Connection { get; private set; }

    // Constructor privado: evita que se creen instancias desde fuera
    private DatabaseConnection()
    {
        Connection = new SqlConnection(_connectionString);
    }

    // Punto de acceso global único
    public static DatabaseConnection Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new DatabaseConnection();
            }
            return _instance;
        }
    }
}