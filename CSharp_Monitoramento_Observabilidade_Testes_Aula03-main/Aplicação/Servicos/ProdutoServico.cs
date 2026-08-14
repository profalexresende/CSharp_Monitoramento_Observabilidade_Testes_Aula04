// Importa a classe de entidade Produto
using AulasCSharp.Dominio.Entidades;

// Importa a interface do repositório de dados
using AulasCSharp.Dominio.Interfaces;

// Declara o namespace dos serviços da camada de aplicação
namespace AulasCSharp.Aplicacao.Servicos;

// Implementa a lógica e orquestração dos casos de uso da aplicação
public class ProdutoServico : IProdutoServico
{
    // Declara o campo privado e somente leitura para armazenar o repositório
    private readonly IProdutoRepositorio _repositorio;

    // Recebe a implementação do repositório via Injeção de Dependência
    public ProdutoServico(IProdutoRepositorio repositorio)
    {
        // Armazena a instância injetada no campo privado
        _repositorio = repositorio;
    }

    // Repassa a chamada de listagem diretamente para o repositório
    public IEnumerable<Produto> ListarTodos() => _repositorio.ObterTodos();

    // Repassa a busca por ID diretamente para o repositório
    public Produto? BuscarPorId(Guid id) => _repositorio.ObterPorId(id);

    // Caso de uso de criação: instancia a entidade (que valida) e salva via repositório
    public Produto Criar(string nome, decimal preco, int estoque)
    {
        // Instancia a entidade Produto (se as regras falharem, lança exceção aqui)
        var produto = new Produto(nome, preco, estoque);

        // Envia a entidade validada para ser gravada pelo repositório
        _repositorio.Adicionar(produto);

        // Retorna o objeto do produto criado para quem chamou o serviço
        return produto;
    }
}
