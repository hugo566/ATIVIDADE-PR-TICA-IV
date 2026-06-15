using Estacionamento.Enums;

namespace Estacionamento.Models
{
    public class Caminhao : Veiculo
    {
        public override decimal ValorPorHora => 18.00m;
        public decimal TaxaCarga { get; private set; }

        public Caminhao(string placa, string modelo, string cor, decimal taxaCarga = 25.00m)
            : base(placa, modelo, cor)
        {
            if (taxaCarga < 0)
                throw new ArgumentException("Taxa de carga não pode ser negativa.");

            TipoVeiculo = TipoVeiculo.Caminhao;
            TaxaCarga = taxaCarga;
        }

        public override decimal CalcularCobranca(TimeSpan permanencia)
        {
            decimal horas = CalcularHoras(permanencia);
            if (horas == 0)
                return 0m;

            return (horas * ValorPorHora) + TaxaCarga;
        }
    }
}
