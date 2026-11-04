using System;
using System.Collections.Generic;
using System.Text;
using PedidoSync.Domain.Comun;

namespace PedidoSync.Domain.Comun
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
