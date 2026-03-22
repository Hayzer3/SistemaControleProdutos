using System;
using System.Collections.Generic;
using System.Text;
using SistemaControleProdutos.Domain.Entities;

namespace SistemaControleProdutos.Domain.Interfaces
{
    internal interface IProdutoRepository
    {
        void AdicionarProduto(Produto produto);

        IEnumerable<Produto> ObterTodosProdutos();
    }
}
