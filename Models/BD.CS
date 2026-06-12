using Microsoft.Data.SqlClient;
using Dapper;

namespace TP03.Models
{
    public static class BD
    {
        private static string _connectionString = @"Server=.;Database=AhorcadoDB;Trusted_Connection=True;";

        public static List<string> ObtenerPalabras()
        {
            List<string> lista = new List<string>();

            using (SqlConnection db = new SqlConnection(_connectionString))
            {
                string sql = "SELECT Palabra FROM Palabras";
                lista = db.Query<string>(sql).ToList();
            }
            return lista;
        }
        public static void InsertarPalabra(string nuevaPalabra)
        {
            using (SqlConnection db = new SqlConnection(_connectionString))
            {
                string sql = "INSERT INTO Palabras (Palabra) VALUES (@nuevaPalabra)";
                db.Execute(sql, new { nuevaPalabra });
            }
        }
    }
}