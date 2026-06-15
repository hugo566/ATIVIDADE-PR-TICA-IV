using Estacionamento.Enums;

namespace Estacionamento.Models
{
    public abstract class Veiculo
    {
        public int Id { get; set; }
        public string Placa { get; set; }
        public string Modelo { get; set; }
        public string Cor { get; set; }
        public TipoVeiculo TipoVeiculo { get; set; }
        public DateTime CriadoEm { get; set; }

        protected Veiculo(string placa, string modelo, string cor)
        {
            if (string.IsNullOrWhiteSpace(placa))
                throw new ArgumentException("Placa não pode ser vazia.");
            if (string.IsNullOrWhiteSpace(modelo))
                throw new ArgumentException("Modelo não pode ser vazio.");
            if (string.IsNullOrWhiteSpace(cor))
                throw new ArgumentException("Cor não pode ser vazia.");

            Placa = placa.ToUpper().Trim();
            Modelo = modelo.Trim();
            Cor = cor.Trim();
            CriadoEm = DateTime.Now;
        }

        public abstract decimal ValorPorHora { get; }
        public abstract decimal CalcularCobranca(TimeSpan permanencia);

        protected decimal CalcularHoras(TimeSpan permanencia)
        {
            if (permanencia.TotalMinutes <= 15)
                return 0m;

            int horasCompletas = (int)permanencia.TotalHours;
            int minutosRestantes = permanencia.Minutes;

            if (minutosRestantes > 30)
                horasCompletas++;

            return horasCompletas == 0 ? 1 : horasCompletas;
        }

        public override string ToString()
        {
            return $"[{TipoVeiculo}] {Placa} - {Modelo} ({Cor})";
        }
    }
}
