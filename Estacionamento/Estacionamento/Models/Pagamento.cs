using Estacionamento.Enums;

namespace Estacionamento.Models
{
    public class Pagamento
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public decimal Valor { get; set; }
        public TipoPagamento TipoPagamento { get; set; }
        public DateTime DataHora { get; set; }

        public Pagamento(int ticketId, decimal valor, TipoPagamento tipoPagamento)
        {
            if (valor <= 0)
                throw new ArgumentException("Valor do pagamento deve ser maior que zero.");

            TicketId = ticketId;
            Valor = valor;
            TipoPagamento = tipoPagamento;
            DataHora = DateTime.Now;
        }

        public Pagamento() { }

        public static Pagamento Criar(int ticketId, decimal valorDevido, TipoPagamento tipo, decimal valorInformado)
        {
            if (valorInformado < valorDevido)
                throw new InvalidOperationException(
                    $"Valor informado ({valorInformado:C}) é inferior ao valor devido ({valorDevido:C}).");

            return new Pagamento(ticketId, valorDevido, tipo);
        }

        public override string ToString()
        {
            return $"Pagamento #{Id} | {TipoPagamento} | {Valor:C} | {DataHora:dd/MM/yyyy HH:mm}";
        }
    }
}
