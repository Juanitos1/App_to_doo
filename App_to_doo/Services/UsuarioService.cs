using MySql.Data.MySqlClient;
using App_to_do.Models;
using Microsoft.Extensions.Configuration;

namespace App_to_do.Services
{
    public class UsuarioService
    {
        private readonly string _connectionString;

        public UsuarioService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MySqlConnection");
        }

        public List<Usuario> ObtenerTodos()
        {
            var usuarios = new List<Usuario>();
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = "SELECT id, usr, pwd, Cargo FROM tbl_usuarios";
            using var cmd = new MySqlCommand(sql, conn);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                usuarios.Add(new Usuario
                {
                    Id = Convert.ToInt32(reader["id"]),
                    usr = reader["usr"].ToString(),
                    pwd = reader["pwd"].ToString(),
                    Cargo = reader["Cargo"].ToString()
                });
            }
            return usuarios;
        }

        public void Crear(UsuarioViewModel model)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = "INSERT INTO tbl_usuarios (usr, pwd, Cargo) VALUES (@usr, @pwd, @Cargo)";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@usr", model.usr);
            cmd.Parameters.AddWithValue("@pwd", model.pwd);
            cmd.Parameters.AddWithValue("@Cargo", model.Cargo);
            cmd.ExecuteNonQuery();
        }

        public Usuario ObtenerPorId(int id)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = "SELECT id, usr, pwd, Cargo FROM tbl_usuarios WHERE id = @id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Usuario
                {
                    Id = Convert.ToInt32(reader["id"]),
                    usr = reader["usr"].ToString(),
                    pwd = reader["pwd"].ToString(),
                    Cargo = reader["Cargo"].ToString()
                };
            }
            return null;
        }

        public void Actualizar(UsuarioViewModel model)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = "UPDATE tbl_usuarios SET usr=@usr, pwd=@pwd, Cargo=@Cargo WHERE id=@id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", model.Id);
            cmd.Parameters.AddWithValue("@usr", model.usr);
            cmd.Parameters.AddWithValue("@pwd", model.pwd);
            cmd.Parameters.AddWithValue("@Cargo", model.Cargo);
            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = "DELETE FROM tbl_usuarios WHERE id = @id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}

