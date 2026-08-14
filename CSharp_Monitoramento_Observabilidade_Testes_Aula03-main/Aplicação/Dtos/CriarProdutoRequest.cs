// Declara o namespace dos Objetos de Transferência de Dados
namespace AulasCSharp.Aplicacao.Dtos;

// Declara um Record imutável responsável por receber o payload JSON das requisições POST
public record CriarProdutoRequest(string Nome, decimal Preco, int Estoque);
