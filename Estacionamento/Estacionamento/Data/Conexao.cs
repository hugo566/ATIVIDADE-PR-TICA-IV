using Microsoft.Data.SqlClient;

namespace Estacionamento.Data
{
    public class Conexao
    {
        private readonly string _connectionString;

        public Conexao(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("String de conexão não pode ser vazia.");

            _connectionString = connectionString;
        }

        public SqlConnection Abrir()
        {
            try
            {
                var conn = new SqlConnection(_connectionString);
                conn.Open();
                return conn;
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException(
                    $"Falha ao conectar ao banco de dados: {ex.Message}", ex);
            }
        }

        public bool TestarConexao()
        {
            try
            {
                using var conn = Abrir();
                return conn.State == System.Data.ConnectionState.Open;
            }
            catch
            {
                return false;
            }
        }
    }
}
