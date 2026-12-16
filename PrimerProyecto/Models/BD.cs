using Microsoft.Data.SqlClient;
using Dapper;

public class BD 
{

private readonly string _connectionString =@"Server=localhost;Database=TpDiciembreprog;Integrated Security=True;TrustServerCertificate=True;";

 public List<Bicicleta> ObtenerBicicletas()
 {
   List<Bicicleta> bicicletas = new List<Bicicleta>();
   using (SqlConnection connection = new SqlConnection(_connectionString)) 
   {
    string query = "SELECT * FROM Bicicleta";
    bicicletas = connection.Query<Bicicleta>(query).ToList();
   }
   return bicicletas;
 }

 public void AgregarAlquiler (string NombreCliente, int BicicletaId, int CantidadHoras)

 {
   string query = "INSERT INTO Alquileres (BicicletaId, NombreCliente, CantidadHoras)  VALUES (@BicicletaId, @NombreCliente, @CantidadHoras)";
   using (SqlConnection connection = new SqlConnection(_connectionString)) 
   {
    connection.Execute (query, new {BicicletaId = BicicletaId, NombreCliente = NombreCliente, CantidadHoras = CantidadHoras })
   }

 }

}