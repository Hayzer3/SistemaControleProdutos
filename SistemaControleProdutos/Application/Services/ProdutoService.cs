using SistemaControleProdutos.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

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
    }
}
