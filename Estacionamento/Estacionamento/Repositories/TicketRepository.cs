using Estacionamento.Data;
using Estacionamento.Enums;
using Estacionamento.Models;
using Microsoft.Data.SqlClient;

namespace Estacionamento.Repositories
{
    public class TicketRepository
    {
        private readonly Conexao _conexao;
        private readonly VeiculoRepository _veiculoRepo;

        public TicketRepository(Conexao conexao, VeiculoRepository veiculoRepo)
        {
            _conexao = conexao ?? throw new ArgumentNullException(nameof(conexao));
            _veiculoRepo = veiculoRepo ?? throw new ArgumentNullException(nameof(veiculoRepo));
        }

        public int Inserir(Ticket ticket)
        {
            const string sql = @"
                INSERT INTO Tickets (VeiculoId, Vaga, HoraEntrada, Status, CriadoEm)
                OUTPUT INSERTED.Id
                VALUES (@VeiculoId, @Vaga, @HoraEntrada, @Status, @CriadoEm)";

            try
            {
                using var conn = _conexao.Abrir();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@VeiculoId", ticket.VeiculoId);
                cmd.Parameters.AddWithValue("@Vaga", ticket.Vaga);
                cmd.Parameters.AddWithValue("@HoraEntrada", ticket.HoraEntrada);
                cmd.Parameters.AddWithValue("@Status", (int)ticket.Status);
                cmd.Parameters.AddWithValue("@CriadoEm", ticket.CriadoEm);

                int id = (int)cmd.ExecuteScalar();
                ticket.Id = id;
                return id;
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException($"Erro ao inserir ticket: {ex.Message}", ex);
            }
        }

        public void AtualizarSaida(Ticket ticket)
        {
            const string sql = @"
                UPDATE Tickets
                SET HoraSaida = @HoraSaida, ValorTotal = @ValorTotal, Status = @Status
                WHERE Id = @Id";

            try
            {
                using var conn = _conexao.Abrir();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@HoraSaida", ticket.HoraSaida!.Value);
                cmd.Parameters.AddWithValue("@ValorTotal", ticket.ValorTotal!.Value);
                cmd.Parameters.AddWithValue("@Status", (int)ticket.Status);
                cmd.Parameters.AddWithValue("@Id", ticket.Id);
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException($"Erro ao atualizar ticket: {ex.Message}", ex);
            }
        }

        public void AtualizarStatus(int ticketId, StatusTicket status)
        {
            const string sql = "UPDATE Tickets SET Status = @Status WHERE Id = @Id";

            try
            {
                using var conn = _conexao.Abrir();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Status", (int)status);
                cmd.Parameters.AddWithValue("@Id", ticketId);
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException($"Erro ao atualizar status: {ex.Message}", ex);
            }
        }

        public int InserirPagamento(Pagamento pagamento)
        {
            const string sql = @"
                INSERT INTO Pagamentos (TicketId, Valor, TipoPagamento, DataHora)
                OUTPUT INSERTED.Id
                VALUES (@TicketId, @Valor, @TipoPagamento, @DataHora)";

            try
            {
                using var conn = _conexao.Abrir();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TicketId", pagamento.TicketId);
                cmd.Parameters.AddWithValue("@Valor", pagamento.Valor);
                cmd.Parameters.AddWithValue("@TipoPagamento", (int)pagamento.TipoPagamento);
                cmd.Parameters.AddWithValue("@DataHora", pagamento.DataHora);

                int id = (int)cmd.ExecuteScalar();
                pagamento.Id = id;
                return id;
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException($"Erro ao registrar pagamento: {ex.Message}", ex);
            }
        }

        public Ticket BuscarPorId(int id)
        {
            const string sql = @"
                SELECT t.Id, t.VeiculoId, t.Vaga, t.HoraEntrada, t.HoraSaida,
                       t.ValorTotal, t.Status, t.CriadoEm
                FROM Tickets t
                WHERE t.Id = @Id";

            try
            {
                using var conn = _conexao.Abrir();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                using var reader = cmd.ExecuteReader();
                if (!reader.Read()) return null;

                return MapearTicket(reader);
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException($"Erro ao buscar ticket: {ex.Message}", ex);
            }
        }

        public Ticket BuscarTicketAbertoporPlaca(string placa)
        {
            const string sql = @"
                SELECT t.Id, t.VeiculoId, t.Vaga, t.HoraEntrada, t.HoraSaida,
                       t.ValorTotal, t.Status, t.CriadoEm
                FROM Tickets t
                INNER JOIN Veiculos v ON t.VeiculoId = v.Id
                WHERE v.Placa = @Placa AND t.Status = 0";

            try
            {
                using var conn = _conexao.Abrir();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Placa", placa.ToUpper().Trim());

                using var reader = cmd.ExecuteReader();
                return reader.Read() ? MapearTicket(reader) : null;
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException($"Erro ao buscar ticket aberto: {ex.Message}", ex);
            }
        }

        public List<Ticket> ListarAbertos()
        {
            const string sql = @"
                SELECT t.Id, t.VeiculoId, t.Vaga, t.HoraEntrada, t.HoraSaida,
                       t.ValorTotal, t.Status, t.CriadoEm
                FROM Tickets t
                WHERE t.Status = 0
                ORDER BY t.HoraEntrada ASC";

            var lista = new List<Ticket>();

            try
            {
                using var conn = _conexao.Abrir();
                using var cmd = new SqlCommand(sql, conn);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                    lista.Add(MapearTicket(reader));

                return lista;
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException($"Erro ao listar tickets: {ex.Message}", ex);
            }
        }

        private Ticket MapearTicket(SqlDataReader reader)
        {
            int veiculoId = reader.GetInt32(1);
            Veiculo veiculo = _veiculoRepo.BuscarPorId(veiculoId);

            var ticket = new Ticket
            {
                Id = reader.GetInt32(0),
                VeiculoId = veiculoId,
                Veiculo = veiculo,
                Vaga = reader.GetString(2),
                HoraEntrada = reader.GetDateTime(3),
                HoraSaida = reader.IsDBNull(4) ? null : reader.GetDateTime(4),
                ValorTotal = reader.IsDBNull(5) ? null : reader.GetDecimal(5),
                Status = (StatusTicket)reader.GetInt32(6),
                CriadoEm = reader.GetDateTime(7)
            };

            return ticket;
        }
    }
}
