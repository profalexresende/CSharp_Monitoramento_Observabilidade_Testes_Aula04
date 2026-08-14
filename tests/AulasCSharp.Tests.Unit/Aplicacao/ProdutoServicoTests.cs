// Importa o serviço de aplicação e entidades
using AulasCSharp.Aplicacao.Servicos;
using AulasCSharp.Dominio.Entidades;
using AulasCSharp.Dominio.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace AulasCSharp.Tests.Unit.Aplicacao;

// 🟢 [NOVO - AULA 04] Suíte de testes unitários com Mock de repositório para a camada de aplicação
public class ProdutoServicoTests
{
    private readonly Mock<IProdutoRepositorio> _repositorioMock;
    private readonly ProdutoServico _servico;

    public ProdutoServicoTests()
    {
        // Instancia o Mock da interface IProdutoRepositorio
        _repositorioMock = new Mock<IProdutoRepositorio>();
        // Injeta a instância simulada no serviço testado
        _servico = new ProdutoServico(_repositorioMock.Object);
    }

    [Fact]
    public void Criar_DadosValidos_DeveSalvarNoRepositorioERetornarProduto()
    {
        // Arrange
        string nome = "Monitor UltraWide";
        decimal preco = 1800.00m;
        int estoque = 8;

        // Act
        var produtoCriado = _servico.Criar(nome, preco, estoque);

        // Assert
        produtoCriado.Should().NotBeNull();
        produtoCriado.Nome.Should().Be(nome);

        // Verifica se o método Adicionar do repositório foi chamado exatamente 1 vez
        _repositorioMock.Verify(r => r.Adicionar(It.Is<Produto>(p => p.Nome == nome)), Times.Once);
    }

    [Fact]
    public void BuscarPorId_ProdutoExistente_DeveRetornarProdutoEsperado()
    {
        // Arrange
        var produtoExistente = new Produto("Cadeira Gamer", 1200.00m, 3);

        // Configura o comportamento do Mock para retornar o produto quando o ID bater
        _repositorioMock.Setup(r => r.ObterPorId(produtoExistente.Id))
                         .Returns(produtoExistente);

        // Act
        var resultado = _servico.BuscarPorId(produtoExistente.Id);

        // Assert
        resultado.Should().NotBeNull();
        resultado!.Id.Should().Be(produtoExistente.Id);
        resultado.Nome.Should().Be("Cadeira Gamer");

        _repositorioMock.Verify(r => r.ObterPorId(produtoExistente.Id), Times.Once);
    }

    [Fact]
    public void BuscarPorId_ProdutoInexistente_DeveRetornarNulo()
    {
        // Arrange
        Guid idInexistente = Guid.NewGuid();
        _repositorioMock.Setup(r => r.ObterPorId(idInexistente))
                        .Returns((Produto?)null);

        // Act
        var resultado = _servico.BuscarPorId(idInexistente);

        // Assert
        resultado.Should().BeNull();
        _repositorioMock.Verify(r => r.ObterPorId(idInexistente), Times.Once);
    }
}

