using Microsoft.Data.SqlClient;
using Dapper;

public class BD 
{

private readonly string _connectionString =@"Server=localhost;Database=TpDiciembreprog;Integrated Security=True;TrustServerCertificate=True;";

 public List<Bicicleta> ObtenerBicicletas()
 {
   List<Bicicleta> bicicletas = new List<Bicicleta>();
   using (SqlConnection connection = new sSqlConnection(-_connectionString)) 
   {
    string query = "SELECT * FROM Bicicletas";
    bicicletas = connection.Query<Patente>(query).ToList();
   }
   return bicicletas;
 }

}