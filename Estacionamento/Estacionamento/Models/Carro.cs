using Estacionamento.Enums;

namespace Estacionamento.Models
{
    public class Carro : Veiculo
    {
        public override decimal ValorPorHora => 10.00m;

        public Carro(string placa, string modelo, string cor)
            : base(placa, modelo, cor)
        {
            TipoVeiculo = TipoVeiculo.Carro;
        }

        public override decimal CalcularCobranca(TimeSpan permanencia)
        {
            decimal horas = CalcularHoras(permanencia);
            return horas * ValorPorHora;
        }
    }
}
