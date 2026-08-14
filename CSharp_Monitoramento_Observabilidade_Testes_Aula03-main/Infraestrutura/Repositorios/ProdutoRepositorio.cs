// Importa a classe de entidade Produto
using AulasCSharp.Dominio.Entidades;

// Importa a interface do repositório
using AulasCSharp.Dominio.Interfaces;

// Declara o namespace correspondente à camada de infraestrutura
namespace AulasCSharp.Infraestrutura.Repositorios;

// Implementa a interface do repositório utilizando uma estrutura em memória
public class ProdutoRepositorio : IProdutoRepositorio
{
    // Cria uma lista privada e somente leitura para simular a tabela do banco de dados
    private readonly List<Produto> _bancoDeDados = new();

    // Construtor da classe de repositório
    public ProdutoRepositorio()
    {
        // Insere o primeiro produto inicial de teste no banco em memória
        _bancoDeDados.Add(new Produto("Notebook Gamer", 4500.00m, 10));

        // Insere o segundo produto inicial de teste no banco em memória
        _bancoDeDados.Add(new Produto("Mouse Vertical", 150.00m, 25));
    }

    // Retorna a coleção completa de produtos mantida na lista
    public IEnumerable<Produto> ObterTodos() => _bancoDeDados;

    // Pesquisa e retorna o primeiro produto correspondente ao ID informado ou null
    public Produto? ObterPorId(Guid id) => _bancoDeDados.FirstOrDefault(p => p.Id == id);

    // Insere o produto recebido dentro da lista em memória
    public void Adicionar(Produto produto) => _bancoDeDados.Add(produto);
}
