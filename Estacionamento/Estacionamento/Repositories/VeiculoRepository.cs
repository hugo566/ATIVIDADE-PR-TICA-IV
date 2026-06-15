using Estacionamento.Data;
using Estacionamento.Enums;
using Estacionamento.Models;
using Microsoft.Data.SqlClient;

namespace Estacionamento.Repositories
{
    public class VeiculoRepository
    {
        private readonly Conexao _conexao;

        public VeiculoRepository(Conexao conexao)
        {
            _conexao = conexao ?? throw new ArgumentNullException(nameof(conexao));
        }

        public int Inserir(Veiculo veiculo)
        {
            const string sql = @"
                INSERT INTO Veiculos (Placa, Modelo, Cor, TipoVeiculo, CriadoEm)
                OUTPUT INSERTED.Id
                VALUES (@Placa, @Modelo, @Cor, @TipoVeiculo, @CriadoEm)";

            try
            {
                using var conn = _conexao.Abrir();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Placa", veiculo.Placa);
                cmd.Parameters.AddWithValue("@Modelo", veiculo.Modelo);
                cmd.Parameters.AddWithValue("@Cor", veiculo.Cor);
                cmd.Parameters.AddWithValue("@TipoVeiculo", (int)veiculo.TipoVeiculo);
                cmd.Parameters.AddWithValue("@CriadoEm", veiculo.CriadoEm);

                int id = (int)cmd.ExecuteScalar();
                veiculo.Id = id;
                return id;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627)
                    throw new InvalidOperationException($"Já existe um veículo com a placa {veiculo.Placa}.", ex);
                throw new InvalidOperationException($"Erro ao inserir veículo: {ex.Message}", ex);
            }
        }

        public Veiculo BuscarPorPlaca(string placa)
        {
            const string sql = "SELECT Id, Placa, Modelo, Cor, TipoVeiculo, CriadoEm FROM Veiculos WHERE Placa = @Placa";

            try
            {
                using var conn = _conexao.Abrir();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Placa", placa.ToUpper().Trim());

                using var reader = cmd.ExecuteReader();
                return reader.Read() ? MapearVeiculo(reader) : null;
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException($"Erro ao buscar veículo: {ex.Message}", ex);
            }
        }

        public Veiculo BuscarPorId(int id)
        {
            const string sql = "SELECT Id, Placa, Modelo, Cor, TipoVeiculo, CriadoEm FROM Veiculos WHERE Id = @Id";

            try
            {
                using var conn = _conexao.Abrir();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                using var reader = cmd.ExecuteReader();
                return reader.Read() ? MapearVeiculo(reader) : null;
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException($"Erro ao buscar veículo: {ex.Message}", ex);
            }
        }

        public List<Veiculo> ListarTodos()
        {
            const string sql = "SELECT Id, Placa, Modelo, Cor, TipoVeiculo, CriadoEm FROM Veiculos ORDER BY CriadoEm DESC";
            var lista = new List<Veiculo>();

            try
            {
                using var conn = _conexao.Abrir();
                using var cmd = new SqlCommand(sql, conn);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                    lista.Add(MapearVeiculo(reader));

                return lista;
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException($"Erro ao listar veículos: {ex.Message}", ex);
            }
        }

        private Veiculo MapearVeiculo(SqlDataReader reader)
        {
            int id = reader.GetInt32(0);
            string placa = reader.GetString(1);
            string modelo = reader.GetString(2);
            string cor = reader.GetString(3);
            TipoVeiculo tipo = (TipoVeiculo)reader.GetInt32(4);
            DateTime criadoEm = reader.GetDateTime(5);

            Veiculo veiculo = tipo switch
            {
                TipoVeiculo.Moto => new Moto(placa, modelo, cor),
                TipoVeiculo.Carro => new Carro(placa, modelo, cor),
                TipoVeiculo.Caminhao => new Caminhao(placa, modelo, cor),
                _ => throw new InvalidOperationException($"Tipo de veículo desconhecido: {tipo}")
            };

            veiculo.Id = id;
            veiculo.CriadoEm = criadoEm;
            return veiculo;
        }
    }
}
