using System;
using SistemaControleProdutos.Domain.Entities;
using SistemaControleProdutos.Domain.Interfaces;
using SistemaControleProdutos.Infrastructure.Persistence;
using SistemaControleProdutos.Application.Services;

namespace SistemaControleProdutos
{
    class Program
    {
        static void Main(string[] args)
        {
            // instanciar as dependências
            IProdutoRepository repository = new ProdutoRepository();
            ProdutoService service = new ProdutoService(repository);

            Console.WriteLine("--- Cadastro de Produtos ---");

            // loop para cadastrar os 2 produtos 
            for (int i = 1; i <= 2; i++)
            {
                Console.WriteLine($"\nProduto {i}:");
                
                Console.WriteLine("Nome:");
                String nome = Console.ReadLine();

                Console.WriteLine("Preço Unitario:");
                decimal  precoUnitario = decimal.Parse(Console.ReadLine());
                
                Console.WriteLine("Quantidade:");
                int quantidade = int.Parse(Console.ReadLine());

                
                Console.WriteLine("Desconto:");
                int desconto = int.Parse(Console.ReadLine());
                
                Produto produto = new Produto(nome, precoUnitario, quantidade, desconto);
                
                repository.AdicionarProduto(produto);
            }

            // exibição e cálculo final
            Console.WriteLine("Relatório dos produtos:");

            service.ExibirRelatorio();
            
            Console.ReadKey();
        }
    }
    
}