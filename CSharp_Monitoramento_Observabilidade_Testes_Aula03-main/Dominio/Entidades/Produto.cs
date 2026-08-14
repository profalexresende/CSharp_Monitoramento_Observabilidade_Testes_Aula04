// Declara o namespace correspondente à estrutura de pastas do domínio
namespace AulasCSharp.Dominio.Entidades;

// Define a classe da entidade principal do modelo de negócio
public class Produto
{
    // Identificador único global (UUID), alterável apenas internamente pela própria classe
    public Guid Id { get; private set; }

    // Nome do produto com valor padrão inicializado como texto vazio
    public string Nome { get; private set; } = string.Empty;

    // Preço unitário do produto
    public decimal Preco { get; private set; }

    // Quantidade em estoque física do produto
    public int Estoque { get; private set; }

    // Construtor público para criar novas instâncias válidas de um Produto
    public Produto(string nome, decimal preco, int estoque)
    {
        // Executa a validação das regras de negócio antes de preencher as propriedades
        Validar(nome, preco, estoque);

        // Gera um novo identificador único de 128 bits para o produto
        Id = Guid.NewGuid();

        // Atribui o nome validado à propriedade
        Nome = nome;

        // Atribui o preço validado à propriedade
        Preco = preco;

        // Atribui a quantidade inicial de estoque à propriedade
        Estoque = estoque;
    }

    // Método estático privado para centralizar a validação dos atributos do domínio
    private static void Validar(string nome, decimal preco, int estoque)
    {
        // Verifica se o nome está em branco, nulo ou contém apenas espaços
        if (string.IsNullOrWhiteSpace(nome))
            // Lança exceção caso a validação do nome falhe
            throw new ArgumentException("O nome do produto é obrigatório.", nameof(nome));

        // Verifica se o preço é menor ou igual a zero
        if (preco <= 0)
            // Lança exceção caso o preço não seja um valor positivo
            throw new ArgumentException("O preço do produto deve ser maior que zero.", nameof(preco));

        // Verifica se a quantidade de estoque é um valor negativo
        if (estoque < 0)
            // Lança exceção impedindo a criação de estoque negativo
            throw new ArgumentException("O estoque não pode ser negativo.", nameof(estoque));
    }
}
