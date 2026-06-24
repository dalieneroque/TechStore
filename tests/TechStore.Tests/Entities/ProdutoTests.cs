using TechStore.Core.Entities;

namespace TechStore.Tests.Entities
{
    public class ProdutoTests
    {
        [Fact]
        public void CriarProduto_Valido_DeveCriarComSucesso()
        {
            // Arrange
            var nome = "Smartphone";
            var descricao = "Smartphone de última geração";
            var preco = 1999.99m;
            var quantidadeEstoque = 50;
            var imagemUrl = "http://example.com/smartphone.jpg";
            var categoriaId = 1;

            // Act
            var produto = new Produto(nome, descricao, preco, quantidadeEstoque, imagemUrl, categoriaId);

            // Assert
            Assert.Equal(nome, produto.Nome);
            Assert.Equal(descricao, produto.Descricao);
            Assert.Equal(preco, produto.Preco);
            Assert.Equal(quantidadeEstoque, produto.QuantidadeEstoque);
            Assert.Equal(imagemUrl, produto.ImagemUrl);
            Assert.Equal(categoriaId, produto.CategoriaId);
            Assert.True(produto.Ativo);
        }

        [Fact]
        public void CriarProduto_NomeVazio_DeveLancarExcecao() 
        {
            //Arrange 
            var nome = "";
            var descricao = "Smartphone de última geração";
            var preco = 1999.99m;
            var quantidadeEstoque = 50;
            var imagemUrl = "http://example.com/smartphone.jpg";
            var categoriaId = 1;

            //Act
            var exception = Assert.Throws<ArgumentException>(() => 
            new Produto(nome, descricao, preco, quantidadeEstoque, imagemUrl, categoriaId));

            //Assert
            Assert.Equal("O nome é obrigatório.", exception.Message);
        }

        [Fact]
        public void CriarProduto_PrecoZero_DeveLancarExcecao() 
        {
            //Arrange
            var nome = "Smartphone";
            var descricao = "Smartphone de última geração";
            var preco = 0m;
            var quantidadeEstoque = 50;
            var imagemUrl = "http://example.com/smartphone.jpg";
            var categoriaId = 1;

            //Act
            var exception = Assert.Throws<ArgumentException>(() => 
            new Produto(nome, descricao, preco, quantidadeEstoque, imagemUrl, categoriaId));

            //Assert
            Assert.Equal("O preço deve ser maior que zero.", exception.Message);
        }

        [Fact]
        public void CriarProduto_EstoqueNegativo_DeveLancarExcecao()
        {
            //Arrange
            var nome = "Smartphone";
            var descricao = "Smartphone de última geração";
            var preco = 1999.99m;
            var quantidadeEstoque = -1;
            var imagemUrl = "http://example.com/smartphone.jpg";
            var categoriaId = 1;

            //Act
            var exception = Assert.Throws<ArgumentException>(() =>
                new Produto(nome, descricao, preco, quantidadeEstoque, imagemUrl, categoriaId));

            //Assert
            Assert.Equal("A quantidade em estoque não pode ser negativa.", exception.Message);
        }

        [Fact]
        public void Atualizar_DadosValidos_DeveAtualizarComSucesso()
        {
            //Arrange
            var produto = new Produto(
                "Smartphone",
                "Smartphone de última geração",
                1999.99m,
                10,
                "http://example.com/smartphone.jpg",
                1
            );

            //Act
            produto.Atualizar(
                "Notebook",
                "Descrição atualizada",
                5000m,
                "http://example.com/notebook-novo.jpg",
                2);

            //Assert
            Assert.Equal("Notebook", produto.Nome);
            Assert.Equal("Descrição atualizada", produto.Descricao);
            Assert.Equal(5000m, produto.Preco);
            Assert.Equal("http://example.com/notebook-novo.jpg", produto.ImagemUrl);
            Assert.Equal(2, produto.CategoriaId);
        }

        [Fact]
        public void Atualizar_NomeVazio_DeveLancarExcecao()
        {
            // Arrange
            var produto = new Produto(
                "Smartphone",
                "Descrição",
                1000m,
                10,
                "imagem.jpg",
                1);

            // Act
            var exception = Assert.Throws<ArgumentException>(() =>
                produto.Atualizar(
                    "",
                    "Nova descrição",
                    2000m,
                    "img.jpg",
                    1));

            // Assert
            Assert.Equal("O nome é obrigatório.", exception.Message);
        }

        [Fact]
        public void Atualizar_PrecoInvalido_DeveLancarExcecao()
        {
            // Arrange
            var produto = new Produto(
                "Smartphone",
                "Descrição",
                1000m,
                10,
                "imagem.jpg",
                1);

            // Act
            var exception = Assert.Throws<ArgumentException>(() =>
                produto.Atualizar(
                    "Notebook",
                    "Descrição atualizada",
                    0m,
                    "img.jpg",
                    1));

            // Assert
            Assert.Equal("O preço deve ser maior que zero.", exception.Message);
        }

        [Fact]
        public void AdicionarEstoque_QuantidadeValida_DeveAdicionarAoEstoque()
        {
            //Arrange   
            var produto = new Produto(
                "Smartphone",
                "Smartphone de última geração",
                1999.99m,
                10,
                "http://example.com/smartphone.jpg",
                1
            );

            //Act
            produto.AdicionarEstoque(25); 

            //Assert
            Assert.Equal(35, produto.QuantidadeEstoque);
        }

        [Fact]
        public void AdicionarEstoque_QuantidadeZero_DeveLancarExcecao()
        {
            //Arrange
            var produto = new Produto(
                "Smartphone",
                "Descrição",
                1999.99m,
                10,
                "imagem.jpg",
                1);

            //Act
            var exception = Assert.Throws<ArgumentException>(() => 
            produto.AdicionarEstoque(0));

            //Assert
            Assert.Equal("A quantidade deve ser maior que zero.", exception.Message);
        }

        [Fact]
        public void AdicionarEstoque_QuantidadeNegativa_DeveLancarExcecao()
        {
            //Arrange
            var produto = new Produto(
                "Smartphone",
                "Descrição",
                1999.99m,
                10,
                "imagem.jpg",
                1);

            //Act
            var exception = Assert.Throws<ArgumentException>(() =>
                produto.AdicionarEstoque(-1));

            //Assert
            Assert.Equal("A quantidade deve ser maior que zero.", exception.Message);

        }

        [Fact]
        public void RemoverEstoque_QuantidadeValida_DeveRemoverDoEstoque()
        {
            //Arrange
            var produto = new Produto(
                "Smartphone",
                "Descrição",
                1999.99m,
                10,
                "imagem.jpg",
                1);

            //Act
            produto.RemoverEstoque(5);

            //Assert
            Assert.Equal(5, produto.QuantidadeEstoque);
        }

        [Fact]
        public void RemoverEstoque_QuantidadeMaiorQueEstoque_DeveLancarExcecao()
        {
            //Arrange
            var produto = new Produto(
                "Smartphone",
                "Descrição",
                1999.99m,
                10,
                "imagem.jpg",
                1);

            //Act
            var exception = Assert.Throws<InvalidOperationException>(() =>
            produto.RemoverEstoque(15));

            //Assert
            Assert.Equal("Estoque insuficiente.", exception.Message);
        }

        [Fact]
        public void RemoverEstoque_QuantidadeZero_DeveLancarExcecao()
        {
            //Arrange
            var produto = new Produto(
                "Smartphone",
                "Descrição",
                1999.99m,
                10,
                "imagem.jpg",
                1);

            //Act
            var exception = Assert.Throws<ArgumentException>(() =>
                produto.RemoverEstoque(0));

            //Assert
            Assert.Equal("A quantidade deve ser maior que zero.", exception.Message);
        }

        [Fact]
        public void RemoverEstoque_QuantidadeNegativa_DeveLancarExcecao()
        {
            //Arrange
            var produto = new Produto(
                "Smartphone",
                "Descrição",
                1999.99m,
                10,
                "imagem.jpg",
                1);

            //Act
            var exception = Assert.Throws<ArgumentException>(() =>
                produto.RemoverEstoque(-5));

            //Assert
            Assert.Equal("A quantidade deve ser maior que zero.", exception.Message);
        }

        [Fact]
        public void Ativar_DeveMarcarProdutoComoAtivo()
        {
            var produto = new Produto(
                "Smartphone",
                "Descrição",
                1999.99m,
                10,
                "imagem.jpg",
                1);

            produto.Desativar();

            produto.Ativar();

            Assert.True(produto.Ativo);
        }

        [Fact]
        public void Desativar_DeveMarcarProdutoComoInativo()
        {
            var produto = new Produto(
                "Smartphone",
                "Descrição",
                1999.99m,
                10,
                "imagem.jpg",
                1);

            produto.Desativar();

            Assert.False(produto.Ativo);
        }
    }
}
