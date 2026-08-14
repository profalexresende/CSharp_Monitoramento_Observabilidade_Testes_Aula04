// Importa a entidade Produto
using AulasCSharp.Dominio.Entidades;

// Declara o namespace das interfaces dos serviços de aplicação
namespace AulasCSharp.Aplicacao.Servicos;

// Interface que expõe os casos de uso disponíveis da aplicação
public interface IProdutoServico
{
    // Define o contrato para listar todos os produtos
    IEnumerable<Produto> ListarTodos();

    // Define o contrato para buscar um produto pelo seu identificador
    Produto? BuscarPorId(Guid id);

    // Define o contrato para orquestrar a criação e validação de um novo produto
    Produto Criar(string nome, decimal preco, int estoque);
}
