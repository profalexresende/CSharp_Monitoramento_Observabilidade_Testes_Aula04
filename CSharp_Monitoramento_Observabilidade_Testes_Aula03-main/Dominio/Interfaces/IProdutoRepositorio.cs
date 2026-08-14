// Importa o namespace que contém a entidade Produto
using AulasCSharp.Dominio.Entidades;

// Declara o namespace das interfaces de abstração do domínio
namespace AulasCSharp.Dominio.Interfaces;

// Declara a interface que define os contratos para acesso e persistência de dados
public interface IProdutoRepositorio
{
    // Define o contrato do método que busca e retorna todos os produtos
    IEnumerable<Produto> ObterTodos();

    // Define o contrato do método que busca um produto por ID (pode retornar nulo se não achar)
    Produto? ObterPorId(Guid id);

    // Define o contrato do método para adicionar e salvar um novo produto
    void Adicionar(Produto produto);
}
