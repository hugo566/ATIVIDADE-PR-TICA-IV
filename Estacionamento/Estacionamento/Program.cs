using Estacionamento.Data;
using Estacionamento.Enums;
using Estacionamento.Models;
using Estacionamento.Repositories;

namespace Estacionamento
{
    internal class Program
    {
        private static VeiculoRepository _veiculoRepo;
        private static TicketRepository _ticketRepo;
        private static int _vagaAtual = 1;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            string connectionString = "Server=localhost;Database=EstacionamentoDB;Trusted_Connection=True;TrustServerCertificate=True;";

            try
            {
                var conexao = new Conexao(connectionString);

                if (!conexao.TestarConexao())
                {
                    ExibirErro("Não foi possível conectar ao banco de dados. Verifique a string de conexão.");
                    Console.ReadKey();
                    return;
                }

                _veiculoRepo = new VeiculoRepository(conexao);
                _ticketRepo = new TicketRepository(conexao, _veiculoRepo);

                ExibirSucesso("Conectado ao banco de dados com sucesso!");
                Thread.Sleep(1000);

                ExecutarMenu();
            }
            catch (Exception ex)
            {
                ExibirErro($"Erro crítico na inicialização: {ex.Message}");
                Console.ReadKey();
            }
        }

        static void ExecutarMenu()
        {
            while (true)
            {
                Console.Clear();
                ExibirCabecalho();
                Console.WriteLine("  [1] Registrar entrada de veículo");
                Console.WriteLine("  [2] Registrar saída e pagamento");
                Console.WriteLine("  [3] Consultar veículo por placa");
                Console.WriteLine("  [4] Listar veículos no estacionamento");
                Console.WriteLine("  [5] Listar todos os veículos cadastrados");
                Console.WriteLine("  [0] Sair");
                Console.WriteLine();
                Console.Write("  Opção: ");

                string opcao = Console.ReadLine()?.Trim() ?? "";

                try
                {
                    switch (opcao)
                    {
                        case "1": RegistrarEntrada(); break;
                        case "2": RegistrarSaida(); break;
                        case "3": ConsultarVeiculo(); break;
                        case "4": ListarVeiculosNoEstacionamento(); break;
                        case "5": ListarTodosVeiculos(); break;
                        case "0": Sair(); return;
                        default:
                            ExibirAviso("Opção inválida. Tente novamente.");
                            Pausar();
                            break;
                    }
                }
                catch (InvalidOperationException ex)
                {
                    ExibirErro($"Erro de operação: {ex.Message}");
                    Pausar();
                }
                catch (Exception ex)
                {
                    ExibirErro($"Erro inesperado: {ex.Message}");
                    Pausar();
                }
            }
        }

        static void RegistrarEntrada()
        {
            Console.Clear();
            ExibirCabecalho("REGISTRAR ENTRADA");

            string placa = LerObrigatorio("  Placa do veículo: ").ToUpper();

            Ticket ticketExistente = _ticketRepo.BuscarTicketAbertoporPlaca(placa);
            if (ticketExistente != null)
            {
                ExibirAviso($"Veículo com placa {placa} já está no estacionamento (Ticket #{ticketExistente.Id}, Vaga {ticketExistente.Vaga}).");
                Pausar();
                return;
            }

            Veiculo veiculo = _veiculoRepo.BuscarPorPlaca(placa);

            if (veiculo == null)
            {
                Console.WriteLine();
                Console.WriteLine("  Veículo não cadastrado. Preencha os dados abaixo:");
                Console.WriteLine();

                string modelo = LerObrigatorio("  Modelo: ");
                string cor = LerObrigatorio("  Cor: ");
                TipoVeiculo tipo = LerTipoVeiculo();
                decimal taxaCarga = 25.00m;

                if (tipo == TipoVeiculo.Caminhao)
                {
                    taxaCarga = LerDecimal("  Taxa de carga (R$) [padrão: 25,00]: ", 25.00m);
                }

                veiculo = CriarVeiculo(placa, modelo, cor, tipo, taxaCarga);
                _veiculoRepo.Inserir(veiculo);
                ExibirSucesso($"Veículo cadastrado com sucesso! ID: {veiculo.Id}");
            }
            else
            {
                Console.WriteLine();
                ExibirSucesso($"Veículo encontrado: {veiculo}");
            }

            string vaga = $"A{_vagaAtual:D3}";
            _vagaAtual++;

            var ticket = new Ticket(veiculo, vaga);
            _ticketRepo.Inserir(ticket);

            Console.WriteLine();
            Console.WriteLine("  ╔══════════════════════════════════════╗");
            Console.WriteLine("  ║           TICKET DE ENTRADA          ║");
            Console.WriteLine("  ╠══════════════════════════════════════╣");
            Console.WriteLine($"  ║  Ticket #: {ticket.Id,-27}║");
            Console.WriteLine($"  ║  Vaga:     {ticket.Vaga,-27}║");
            Console.WriteLine($"  ║  Veículo:  {veiculo.Placa,-27}║");
            Console.WriteLine($"  ║  Modelo:   {veiculo.Modelo,-27}║");
            Console.WriteLine($"  ║  Tipo:     {veiculo.TipoVeiculo,-27}║");
            Console.WriteLine($"  ║  Entrada:  {ticket.HoraEntrada:dd/MM/yyyy HH:mm,-22}║");
            Console.WriteLine("  ╚══════════════════════════════════════╝");

            Pausar();
        }

        static void RegistrarSaida()
        {
            Console.Clear();
            ExibirCabecalho("REGISTRAR SAÍDA E PAGAMENTO");

            string placa = LerObrigatorio("  Placa do veículo: ").ToUpper();

            Ticket ticket = _ticketRepo.BuscarTicketAbertoporPlaca(placa);

            if (ticket == null)
            {
                ExibirAviso($"Nenhum ticket aberto encontrado para a placa {placa}.");
                Pausar();
                return;
            }

            ticket.RegistrarSaida();
            _ticketRepo.AtualizarSaida(ticket);

            TimeSpan permanencia = ticket.ObterPermanencia();

            Console.WriteLine();
            Console.WriteLine("  ╔══════════════════════════════════════╗");
            Console.WriteLine("  ║           RESUMO DA SAÍDA            ║");
            Console.WriteLine("  ╠══════════════════════════════════════╣");
            Console.WriteLine($"  ║  Ticket #: {ticket.Id,-27}║");
            Console.WriteLine($"  ║  Vaga:     {ticket.Vaga,-27}║");
            Console.WriteLine($"  ║  Veículo:  {ticket.Veiculo.Placa,-27}║");
            Console.WriteLine($"  ║  Entrada:  {ticket.HoraEntrada:dd/MM/yyyy HH:mm,-22}║");
            Console.WriteLine($"  ║  Saída:    {ticket.HoraSaida!.Value:dd/MM/yyyy HH:mm,-22}║");
            Console.WriteLine($"  ║  Duração:  {permanencia:hh\\:mm} (hh:mm)             ║");

            if (permanencia.TotalMinutes <= 15)
            {
                Console.WriteLine("  ║  Tolerância: dentro dos 15 minutos  ║");
                Console.WriteLine($"  ║  VALOR TOTAL: {0m,-24:C}║");
            }
            else
            {
                Console.WriteLine($"  ║  VALOR TOTAL: {ticket.ValorTotal!.Value,-24:C}║");

                if (ticket.Veiculo is Caminhao caminhao)
                    Console.WriteLine($"  ║  (incl. taxa de carga: {caminhao.TaxaCarga,-15:C})║");
            }

            Console.WriteLine("  ╚══════════════════════════════════════╝");

            if (ticket.ValorTotal == 0m)
            {
                ExibirSucesso("Permanência dentro da tolerância de 15 minutos. Sem cobrança!");
                ticket.AplicarPagamento(new Pagamento(ticket.Id, 0.01m, TipoPagamento.Dinheiro));
                _ticketRepo.AtualizarStatus(ticket.Id, StatusTicket.Pago);
                Pausar();
                return;
            }

            Console.WriteLine();
            Console.WriteLine("  Forma de pagamento:");
            Console.WriteLine("  [1] Dinheiro");
            Console.WriteLine("  [2] Cartão");
            Console.Write("  Opção: ");

            string opcaoPag = Console.ReadLine()?.Trim() ?? "";
            TipoPagamento tipoPagamento = opcaoPag switch
            {
                "1" => TipoPagamento.Dinheiro,
                "2" => TipoPagamento.Cartao,
                _ => throw new InvalidOperationException("Forma de pagamento inválida.")
            };

            decimal valorInformado = LerDecimal($"  Valor recebido (mínimo {ticket.ValorTotal:C}): ", ticket.ValorTotal.Value);

            Pagamento pagamento = Pagamento.Criar(ticket.Id, ticket.ValorTotal.Value, tipoPagamento, valorInformado);
            _ticketRepo.InserirPagamento(pagamento);
            ticket.AplicarPagamento(pagamento);
            _ticketRepo.AtualizarStatus(ticket.Id, StatusTicket.Pago);

            decimal troco = valorInformado - ticket.ValorTotal.Value;

            Console.WriteLine();
            ExibirSucesso("Pagamento registrado com sucesso!");

            if (tipoPagamento == TipoPagamento.Dinheiro && troco > 0)
                Console.WriteLine($"  Troco: {troco:C}");

            Pausar();
        }

        static void ConsultarVeiculo()
        {
            Console.Clear();
            ExibirCabecalho("CONSULTAR VEÍCULO");

            string placa = LerObrigatorio("  Placa: ").ToUpper();
            Veiculo veiculo = _veiculoRepo.BuscarPorPlaca(placa);

            if (veiculo == null)
            {
                ExibirAviso($"Veículo com placa {placa} não encontrado.");
                Pausar();
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"  Placa:  {veiculo.Placa}");
            Console.WriteLine($"  Modelo: {veiculo.Modelo}");
            Console.WriteLine($"  Cor:    {veiculo.Cor}");
            Console.WriteLine($"  Tipo:   {veiculo.TipoVeiculo}");
            Console.WriteLine($"  Valor/Hora: {veiculo.ValorPorHora:C}");

            if (veiculo is Caminhao c)
                Console.WriteLine($"  Taxa de carga: {c.TaxaCarga:C}");

            Ticket ticket = _ticketRepo.BuscarTicketAbertoporPlaca(placa);
            if (ticket != null)
            {
                Console.WriteLine();
                Console.WriteLine($"  ► Veículo no estacionamento | Vaga: {ticket.Vaga} | Entrada: {ticket.HoraEntrada:HH:mm}");
                Console.WriteLine($"    Permanência atual: {ticket.ObterPermanencia():hh\\:mm} | Valor estimado: {ticket.CalcularValor():C}");
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("  Veículo não está no estacionamento no momento.");
            }

            Pausar();
        }

        static void ListarVeiculosNoEstacionamento()
        {
            Console.Clear();
            ExibirCabecalho("VEÍCULOS NO ESTACIONAMENTO");

            List<Ticket> tickets = _ticketRepo.ListarAbertos();

            if (tickets.Count == 0)
            {
                ExibirAviso("Nenhum veículo no estacionamento no momento.");
                Pausar();
                return;
            }

            Console.WriteLine($"  {"#",-6} {"Placa",-10} {"Modelo",-18} {"Tipo",-10} {"Vaga",-6} {"Entrada",-18} {"Permanência",-12} {"Valor Est.",-10}");
            Console.WriteLine("  " + new string('─', 95));

            foreach (var t in tickets)
            {
                TimeSpan perm = t.ObterPermanencia();
                decimal valorEst = t.CalcularValor();
                Console.WriteLine($"  {t.Id,-6} {t.Veiculo?.Placa,-10} {t.Veiculo?.Modelo,-18} {t.Veiculo?.TipoVeiculo,-10} {t.Vaga,-6} {t.HoraEntrada:dd/MM HH:mm,-18} {perm:hh\\:mm,-12} {valorEst,-10:C}");
            }

            Console.WriteLine();
            Console.WriteLine($"  Total de veículos: {tickets.Count}");

            Pausar();
        }

        static void ListarTodosVeiculos()
        {
            Console.Clear();
            ExibirCabecalho("TODOS OS VEÍCULOS CADASTRADOS");

            List<Veiculo> veiculos = _veiculoRepo.ListarTodos();

            if (veiculos.Count == 0)
            {
                ExibirAviso("Nenhum veículo cadastrado.");
                Pausar();
                return;
            }

            Console.WriteLine($"  {"ID",-6} {"Placa",-10} {"Modelo",-20} {"Cor",-12} {"Tipo",-10} {"R$/h",-8}");
            Console.WriteLine("  " + new string('─', 70));

            foreach (var v in veiculos)
                Console.WriteLine($"  {v.Id,-6} {v.Placa,-10} {v.Modelo,-20} {v.Cor,-12} {v.TipoVeiculo,-10} {v.ValorPorHora,-8:C}");

            Console.WriteLine();
            Console.WriteLine($"  Total: {veiculos.Count} veículo(s)");

            Pausar();
        }

        static void Sair()
        {
            Console.Clear();
            ExibirCabecalho();
            Console.WriteLine("  Encerrando o sistema...");
            Thread.Sleep(800);
        }

        static Veiculo CriarVeiculo(string placa, string modelo, string cor, TipoVeiculo tipo, decimal taxaCarga)
        {
            return tipo switch
            {
                TipoVeiculo.Moto => new Moto(placa, modelo, cor),
                TipoVeiculo.Carro => new Carro(placa, modelo, cor),
                TipoVeiculo.Caminhao => new Caminhao(placa, modelo, cor, taxaCarga),
                _ => throw new InvalidOperationException("Tipo de veículo inválido.")
            };
        }

        static TipoVeiculo LerTipoVeiculo()
        {
            while (true)
            {
                Console.WriteLine("  Tipo de veículo:");
                Console.WriteLine("  [1] Moto    - R$ 5,00/h");
                Console.WriteLine("  [2] Carro   - R$ 10,00/h");
                Console.WriteLine("  [3] Caminhão - R$ 18,00/h + taxa de carga");
                Console.Write("  Opção: ");

                string entrada = Console.ReadLine()?.Trim() ?? "";

                if (entrada == "1") return TipoVeiculo.Moto;
                if (entrada == "2") return TipoVeiculo.Carro;
                if (entrada == "3") return TipoVeiculo.Caminhao;

                ExibirAviso("Opção inválida. Tente novamente.");
            }
        }

        static string LerObrigatorio(string label)
        {
            while (true)
            {
                Console.Write(label);
                string valor = Console.ReadLine()?.Trim() ?? "";
                if (!string.IsNullOrWhiteSpace(valor)) return valor;
                ExibirAviso("Campo obrigatório. Tente novamente.");
            }
        }

        static decimal LerDecimal(string label, decimal minimo)
        {
            while (true)
            {
                Console.Write(label);
                string entrada = Console.ReadLine()?.Trim().Replace(",", ".") ?? "";

                if (decimal.TryParse(entrada, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out decimal valor))
                {
                    if (valor >= minimo) return valor;
                    ExibirAviso($"Valor mínimo: {minimo:C}. Tente novamente.");
                }
                else
                {
                    ExibirAviso("Valor inválido. Use números (ex: 15.50 ou 15,50).");
                }
            }
        }

        static void ExibirCabecalho(string subtitulo = "")
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("  ╔══════════════════════════════════════╗");
            Console.WriteLine("  ║       SISTEMA DE ESTACIONAMENTO      ║");
            if (!string.IsNullOrEmpty(subtitulo))
            {
                string centrado = subtitulo.PadLeft((38 + subtitulo.Length) / 2).PadRight(38);
                Console.WriteLine($"  ║  {centrado}║");
            }
            Console.WriteLine("  ╚══════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();
        }

        static void ExibirSucesso(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"  ✔ {msg}");
            Console.ResetColor();
        }

        static void ExibirAviso(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"  ⚠ {msg}");
            Console.ResetColor();
        }

        static void ExibirErro(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  ✖ {msg}");
            Console.ResetColor();
        }

        static void Pausar()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  Pressione qualquer tecla para continuar...");
            Console.ResetColor();
            Console.ReadKey(true);
        }
    }
}
