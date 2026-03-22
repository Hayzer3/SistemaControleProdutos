using SistemaControleProdutos.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using SistemaControleProdutos.Domain.Entities;

namespace SistemaControleProdutos.Application.Services
{
    internal class ProdutoService
    {
        private readonly IProdutoRepository _produtoRepository;

        public ProdutoService(IProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
        }

        // exibirrelatorio
        public void ExibirRelatorio()
        {
            var produtos = _produtoRepository.ObterTodosProdutos();

            Produto maiorProduto = null;
            decimal maiorCusto = 0;

            Console.WriteLine("Detalhes dos produtos: \n");
            
            foreach (var produto in produtos)
            {
                Console.WriteLine();
                produto.ExibirDetalhes();

                decimal total = produto.CalcularCustoTotal();
                decimal final = produto.CalcularCustoFinal();

                Console.WriteLine($"Custo Total: {total:0.00}");

                if (total > 5000)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Desconto Aplicado: {produto.GetDesconto()}%");
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Sem desconto aplicado");
                    Console.ResetColor();
                }
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine($"Custo Final: {final:0.00}");
                Console.ResetColor();

                if (final > maiorCusto)
                {
                    maiorCusto = final;
                    maiorProduto = produto;
                }
                
            }   
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine();
            Console.WriteLine($"O produto com maior custo final é: {maiorProduto.GetNome()}");
            Console.ResetColor();
        }
    }
}
