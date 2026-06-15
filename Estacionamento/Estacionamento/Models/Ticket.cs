using Estacionamento.Enums;

namespace Estacionamento.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public int VeiculoId { get; set; }
        public Veiculo Veiculo { get; set; }
        public string Vaga { get; set; }
        public DateTime HoraEntrada { get; set; }
        public DateTime? HoraSaida { get; set; }
        public decimal? ValorTotal { get; set; }
        public StatusTicket Status { get; set; }
        public DateTime CriadoEm { get; set; }
        public Pagamento Pagamento { get; set; }

        public Ticket(Veiculo veiculo, string vaga)
        {
            Veiculo = veiculo ?? throw new ArgumentNullException(nameof(veiculo));
            VeiculoId = veiculo.Id;

            if (string.IsNullOrWhiteSpace(vaga))
                throw new ArgumentException("Vaga não pode ser vazia.");

            Vaga = vaga.ToUpper().Trim();
            HoraEntrada = DateTime.Now;
            Status = StatusTicket.Aberto;
            CriadoEm = DateTime.Now;
        }

        public Ticket() { }

        public TimeSpan ObterPermanencia()
        {
            DateTime saida = HoraSaida ?? DateTime.Now;
            return saida - HoraEntrada;
        }

        public decimal CalcularValor()
        {
            if (Veiculo == null)
                throw new InvalidOperationException("Veículo não associado ao ticket.");

            TimeSpan permanencia = ObterPermanencia();
            return Veiculo.CalcularCobranca(permanencia);
        }

        public void RegistrarSaida()
        {
            if (Status != StatusTicket.Aberto)
                throw new InvalidOperationException("Ticket já foi encerrado.");

            HoraSaida = DateTime.Now;
            ValorTotal = CalcularValor();
        }

        public void AplicarPagamento(Pagamento pagamento)
        {
            if (pagamento == null)
                throw new ArgumentNullException(nameof(pagamento));
            if (Status != StatusTicket.Aberto)
                throw new InvalidOperationException("Ticket já foi encerrado.");
            if (ValorTotal == null)
                throw new InvalidOperationException("Registre a saída antes de pagar.");

            Pagamento = pagamento;
            Status = StatusTicket.Pago;
        }

        public override string ToString()
        {
            string duracao = ObterPermanencia().ToString(@"hh\:mm");
            string valor = ValorTotal.HasValue ? ValorTotal.Value.ToString("C") : "Pendente";
            return $"Ticket #{Id} | Vaga {Vaga} | {Veiculo?.Placa} | Entrada: {HoraEntrada:dd/MM/yyyy HH:mm} | Duração: {duracao} | Valor: {valor} | Status: {Status}";
        }
    }
}
