using MySql.Data.MySqlClient;
using Microsoft.Extensions.Configuration;
using App_to_do.Models;

namespace App_to_do.Services
{
    public class AuthService
    {
        private readonly string _connectionString;

        public AuthService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MySqlConnection")
                             ?? throw new InvalidOperationException("Cadena de conexión no configurada.");
        }

        public Usuario ValidarUsuario(string usuario, string password)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = @"SELECT id, usr, pwd, Cargo FROM tbl_usuarios WHERE usr=@usr AND pwd=@pwd";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@usr", usuario);
            cmd.Parameters.AddWithValue("@pwd", password);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new Usuario
                {
                    Id = Convert.ToInt32(reader["id"]),
                    usr = reader["usr"].ToString() ?? "",
                    pwd = reader["pwd"].ToString() ?? "",
                    Cargo = reader["Cargo"].ToString() ?? "Usuario"
                };
            }
            return null;
        }
    }
}
