using System;
using System.Collections.Generic;
using System.Text;
using PedidoSync.Domain.Comun;
using PedidoSync.Domain.Produtos;

namespace PedidoSync.Domain.Tests.Produtos
{
    public class ProdutoTestes
    {
        [Fact]
        public void Construtor_ComDadosValidos_NormalizaSku()
        {
            var produto = new Produto(" abc-123  ", "Camiseta", 49.90m, 10);
            Assert.Equal("ABC-123", produto.Sku);
            Assert.Equal(10, produto.QuantidadeEmEstoque);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-100)]
        public void Construtor_ComPrecoInvalido_LancaDomainException(decimal precoInvalido)
        {
            var acao = () => new Produto("ABC-123", "Camiseta", precoInvalido, 10);
            Assert.Throws<DomainException>(acao);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Construtor_ComSkuVazio_LancaDomainException(string skuInvalido)
        {
            var acao = () => new Produto(skuInvalido, "Camiseta", 49.90m, 10);
            Assert.Throws<DomainException>(acao);
        }

        [Fact]
        public void BaixarEstoque_ComQuantidadeDisponivel_ReduzEstoque()
        {
            var produto = new Produto("ABC-123", "Camiseta", 49.90m, 10);
            produto.BaixarEstoque(3);
            Assert.Equal(7, produto.QuantidadeEmEstoque);
        }

        [Fact]
        public void BaixarEstoque_AcimaDoDisponivel_LancaExcessaoENaoAlteraEstoque()
        {
            var produto = new Produto("ABC-123", "Camiseta", 49.90m, 10);
            var acao = () => produto.BaixarEstoque(11);

           var erro = Assert.Throws<DomainException>(acao);
            Assert.Equal("Não é possível baixar mais do que a quantidade em estoque.", erro.Message);   
            Assert.Equal(10, produto.QuantidadeEmEstoque);
        }

        [Fact]
        public void ReporEstoque_ComQuantidadeValida_SomaAoEstoque()
        {
            var produto = new Produto("ABC-123", "Camiseta", 49.90m, 10);
            produto.ReporEstoque(5);
            Assert.Equal(15, produto.QuantidadeEmEstoque);
        }
    }
}
