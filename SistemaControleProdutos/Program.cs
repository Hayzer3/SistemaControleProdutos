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


            // exibição e cálculo final

        }
    }
}