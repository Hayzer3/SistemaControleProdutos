using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace SistemaControleProdutos.Domain.Entities
{
    public class Produto
    {
        // atributos 
        private Guid Id { get; set; }
        private string Nome { get; set; }
        private decimal PrecoUnitario { get; set; }
        private int Quantidade { get; set; }
        private int Desconto { get; set; }
        private decimal CustoTotal { get; set; }

        // construtor
        protected Produto(string nome, decimal precoUnitario, decimal custoTotal, int quantidade, int desconto)
        {
            Id = Guid.NewGuid();
            Nome = nome;
            PrecoUnitario = precoUnitario;
            CustoTotal = custoTotal;
            Quantidade = quantidade;
            Desconto = desconto;
        }


        // calcular o custo total
        public decimal CalcularCustoTotal()
        {
            CustoTotal = PrecoUnitario * Quantidade;
            return CustoTotal;
        }

        // calcular o custo final com desconto
        public decimal CalcularCustoFinal()
        {
            decimal total = CalcularCustoTotal();

            if (total > 5000) 
            {
                return total - (total * (Desconto / 100));
            }

            return total;
        }
    }
}
