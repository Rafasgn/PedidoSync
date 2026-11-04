using System;
using System.Collections.Generic;
using System.Text;
using PedidoSync.Domain.Comun;

namespace PedidoSync.Domain.Produtos
{
    public sealed class Produto
    {
        public Guid Id { get; private set; }
        public string Sku { get; private set; }
        public string Nome { get; private set; }
        public decimal Preco { get; private set; }
        public int QuantidadeEmEstoque { get; private set; }

        private Produto()
        {

            Sku = null!;
            Nome = null!;

        }

        public Produto(string sku, string nome, decimal preco, int quantidadeInicial)
        {
            if (string.IsNullOrWhiteSpace(sku)) throw new DomainException("SKU é obrigatório.");
            if (string.IsNullOrWhiteSpace(nome)) throw new DomainException("Nome é obrigatório.");
            if (preco <= 0) throw new DomainException("Preço deve ser maior que zero.");
            if (quantidadeInicial < 0) throw new DomainException("Estoque inicial não pode ser negativo.");

            Id = Guid.NewGuid();
            Sku = sku.Trim().ToUpperInvariant();
            Nome = nome.Trim();
            Preco = preco;
            QuantidadeEmEstoque = quantidadeInicial;
        }


        public void BaixarEstoque(int quantidade)
        {
            if (quantidade <= 0)
                throw new DomainException("A quantidade a ser baixada deve ser maior que zero.");
            if (quantidade > QuantidadeEmEstoque)
                throw new DomainException("Não é possível baixar mais do que a quantidade em estoque.");
            QuantidadeEmEstoque -= quantidade;
        }

        public void ReporEstoque(int quantidade)
        {
            if (quantidade <= 0)
                throw new DomainException("A quantidade a ser reposta deve ser maior que zero.");
            QuantidadeEmEstoque += quantidade;
        }

        public void AlterarPreco(decimal novoPreco)
        {
            if (novoPreco <= 0)
                throw new DomainException("O preço deve ser maior que zero.");
            Preco = novoPreco;
        }   
    }
}
