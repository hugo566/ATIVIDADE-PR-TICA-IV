using Estacionamento.Enums;

namespace Estacionamento.Models
{
    public class Moto : Veiculo
    {
        public override decimal ValorPorHora => 5.00m;

        public Moto(string placa, string modelo, string cor)
            : base(placa, modelo, cor)
        {
            TipoVeiculo = TipoVeiculo.Moto;
        }

        public override decimal CalcularCobranca(TimeSpan permanencia)
        {
            decimal horas = CalcularHoras(permanencia);
            return horas * ValorPorHora;
        }
    }
}
