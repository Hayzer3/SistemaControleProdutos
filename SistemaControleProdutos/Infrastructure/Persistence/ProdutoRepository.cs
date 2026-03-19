using System;
using System.Collections.Generic;
using System.Text;
using SistemaControleProdutos.Domain.Entities;
using SistemaControleProdutos.Domain.Interfaces;

namespace SistemaControleProdutos.Infrastructure.Persistence
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly List<Produto> _produtos = new();

        public void AdicionarProduto(Produto produto)
        {
            _produtos.Add(produto);
        }

        public IEnumerable<Produto> ObterTodosProdutos()
        {
            return _produtos;
        }
    }
}   
