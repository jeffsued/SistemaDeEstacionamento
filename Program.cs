using System.Xml;
using SistemaDeEstacionamento.Models;
using SistemaDeEstacionamento.Utils;


decimal precoInicial = TerminalUtils.ReadData(Convert.ToDecimal, "Seja bem vindo ao sistema de estacionamento!\nDigite o preço inicial:",true);
decimal precoPorHora = TerminalUtils.ReadData(Convert.ToDecimal, "Digite o preço por hora:",true);

Estacionamento vagas = new Estacionamento(precoInicial, precoPorHora);

string opcao;
bool exibirMenu = true;

while (exibirMenu)
{
    
    TerminalUtils.Write("Digite para acompanhar a seguintes interaçoes");
    TerminalUtils.Write("1 - Cadastrar veículo");
    TerminalUtils.Write("2 - Remover veículos");
    TerminalUtils.Write("3 - Listar veiculos");
    TerminalUtils.Write("4 - Encerrar ");

    opcao = TerminalUtils.Read("Digite sua opção:", true);

    switch (opcao)
    {
        case "1":
            vagas.adicionarVeiculo();
            break;
        case "2":
            vagas.removerVeiculo();
            break;
        case"3":
            vagas.listarVeiculos();
            break;
        case"4":
            exibirMenu = false;
            break;

        default:
        TerminalUtils.Write("Opção inválida");
            break;
    }
        TerminalUtils.Read("Pressione ENTER para continuar",true);
}