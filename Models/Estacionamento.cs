using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SistemaDeEstacionamento.Utils;

namespace SistemaDeEstacionamento.Models
{
    public class Estacionamento
    {
        private decimal precoInicial = 0;
        private decimal precoPorHora = 0;
        private List<string> placas = new List<string>();

        public Estacionamento(decimal precoInicial, decimal precoPorHora)
        {
            this.precoInicial = precoInicial;
            this.precoPorHora = precoPorHora;
        }

        public void adicionarVeiculo()
        {
            placas.Add(TerminalUtils.Read("Digite a placa do veículo:", true));
        }

        public void removerVeiculo()
        {

            string veiculos = TerminalUtils.Read("Digite a placa do veículo:", true);
            decimal tempo = TerminalUtils.ReadData<decimal>(decimal.Parse,
                 data:"Quantas horas ficou estacionado o veículo?",
                 clear:true);
            decimal valorFinal = tempo * precoPorHora + precoInicial;

            Console.WriteLine($"O veículo {veiculos} foi removido e o preço total foi de R$ {valorFinal}");
            if (veiculos != null)
            {
                placas.Remove(veiculos);
            }
        }

        public void listarVeiculos()
        {
            foreach (string p in placas)
            {
                TerminalUtils.Write(p, false);
            }

        }
    }
}
