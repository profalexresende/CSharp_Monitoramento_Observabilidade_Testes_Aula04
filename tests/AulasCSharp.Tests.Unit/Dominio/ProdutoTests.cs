// Importa as entidades do domínio do projeto principal
using AulasCSharp.Dominio.Entidades;
// Importa o FluentAssertions para sintaxe expressiva de asserção
using FluentAssertions;
// Importa o xUnit para anotações e execução de testes
using Xunit;

namespace AulasCSharp.Tests.Unit.Dominio;

// 🟢 [NOVO - AULA 04] Suíte de testes unitários para validar as regras puras do Domínio
public class ProdutoTests
{
    [Fact]
    public void Construtor_DadosValidos_DeveCriarInstanciaComSucesso()
    {
        // Arrange (Preparação)
        string nomeValido = "Notebook Gamer";
        decimal precoValido = 4500.00m;
        int estoqueValido = 10;

        // Act (Ação)
        var produto = new Produto(nomeValido, precoValido, estoqueValido);

        // Assert (Validação/Asserção)
        produto.Should().NotBeNull();
        produto.Id.Should().NotBeEmpty();
        produto.Nome.Should().Be(nomeValido);
        produto.Preco.Should().Be(precoValido);
        produto.Estoque.Should().Be(estoqueValido);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Construtor_NomeInvalido_DeveLancarArgumentException(string nomeInvalido)
    {
        // Arrange
        decimal precoValido = 150.00m;
        int estoqueValido = 5;

        // Act
        Action acao = () => new Produto(nomeInvalido, precoValido, estoqueValido);

        // Assert
        acao.Should().Throw<ArgumentException>()
            .WithMessage("*O nome do produto é obrigatório.*");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10.50)]
    public void Construtor_PrecoInvalido_DeveLancarArgumentException(decimal precoInvalido)
    {
        // Arrange
        string nomeValido = "Mouse Gamer";
        int estoqueValido = 5;

        // Act
        Action acao = () => new Produto(nomeValido, precoInvalido, estoqueValido);

        // Assert
        acao.Should().Throw<ArgumentException>()
            .WithMessage("*O preço do produto deve ser maior que zero.*");
    }

    [Fact]
    public void Construtor_EstoqueNegativo_DeveLancarArgumentException()
    {
        // Arrange
        string nomeValido = "Teclado";
        decimal precoValido = 200.00m;
        int estoqueInvalido = -1;

        // Act
        Action acao = () => new Produto(nomeValido, precoValido, estoqueInvalido);

        // Assert
        acao.Should().Throw<ArgumentException>()
            .WithMessage("*O estoque não pode ser negativo.*");
    }
}




