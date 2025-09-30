using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
using WebApp_MVC.Models;

namespace WebApp_MVC.Data
{
    public class ConexionBD
    {
        private readonly IConfiguration _configuration;
        private string _connectionString;

        public ConexionBD(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultConnection"); //SQLConnection
        }

        public IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        //METODO PARA REALIZAR LA VALIDACION DE USUARIO
        public Usuario ValidarUsuario(string email, string clave)
        {
            using (var connection = CreateConnection())
            {
                //En Produccion, deberias usar hashing para las contraseñas
                string query = @"SELECT 
                                Id,
                                Email,
                                Nombre,
                                Activo
                                FROM Usuarios
                                WHERE Email = @email AND Password = @clave";

                //Este metodo es Depper 
                return connection.QueryFirstOrDefault<Usuario>(query, new {email=email,clave=clave});
            }
        }

        public bool CrearUsuario(Usuario usuario)
        {
            try
            {
                using(var connection = CreateConnection())
                {
                    //VERIFICAMOS SI YA EXISTE EL CORREO ELECTRONICO
                    string verificarEmail = "SELECT COUNT(*) FROM Usuarios WHERE Email = @Email";
                    int emailExiste = connection.ExecuteScalar<int>(verificarEmail, new {usuario.Email});
                    if (emailExiste > 0)
                    {
                        throw new Exception("El Correo ya se encuentra registrado");
                    }

                    //Insertar nuevo usuario
                    string query = @"INSERT INTO Usuarios (Email,Password,Nombre,Activo) VALUES (@Email,@Password,@Nombre,@Activo)";

                    int result = connection.Execute(query, new
                    {
                        usuario.Email,
                        usuario.Password,
                        usuario.Nombre,
                        Activo = true
                    });
                    return result > 0;
                }

                
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al crear usuario: {ex.Message}");
            }
        }
    }
}
