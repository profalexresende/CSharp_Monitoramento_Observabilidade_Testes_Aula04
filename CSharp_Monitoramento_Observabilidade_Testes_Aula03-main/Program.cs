// Importa os DTOs da camada de aplicação
using AulasCSharp.Aplicacao.Dtos;

// Importa os serviços da camada de aplicação
using AulasCSharp.Aplicacao.Servicos;

// Importa os contratos de interface do domínio
using AulasCSharp.Dominio.Interfaces;

// Importa as implementações da camada de infraestrutura
using AulasCSharp.Infraestrutura.Repositorios;

using AulasCSharp.Aplicacao.Middlewares;   
using AulasCSharp.Infraestrutura.Health;   
using Microsoft.AspNetCore.Diagnostics.HealthChecks; 
using Serilog;                            

// Importa a classe estática de métricas e tracing customizados
using AulasCSharp.Infraestrutura.Observabilidade; // 🟢 [NOVO - AULA 03]

// Importa namespaces de configuração do OpenTelemetry
using OpenTelemetry.Metrics;                          	// 🟢 [NOVO - AULA 03]
using OpenTelemetry.Resources;                        	// 🟢 [NOVO - AULA 03]
using OpenTelemetry.Trace;                            	// 🟢 [NOVO - AULA 03]

// Inicializa o construtor da aplicação Web ASP.NET Core
var builder = WebApplication.CreateBuilder(args);

// CONFIGURAÇÃO DO SERILOG (🟢 NOVO - AULA 02)

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] [{CorrelationId}] {Message:lj}{NewLine}{Exception}")
    .WriteTo.File("logs/app-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();  


// Habilita a leitura de metadados das rotas para gerar documentação OpenAPI
builder.Services.AddEndpointsApiExplorer();

// Adiciona o serviço gerador de interface gráfica e documentação do Swagger
builder.Services.AddSwaggerGen();

// Registra a implementação do repositório como Singleton (mantém dados salvos na memória durante toda a execução da API)
builder.Services.AddSingleton<IProdutoRepositorio, ProdutoRepositorio>();

// Registra o serviço da aplicação como Scoped (instância nova criada a cada requisição HTTP recebida)
builder.Services.AddScoped<IProdutoServico, ProdutoServico>();

// 4. REGISTRO DOS HEALTH CHECKS (🟢 NOVO - AULA 02)
// ============================================================================
builder.Services.AddHealthChecks()
    .AddCheck<BancoDadosHealthCheck>("banco_dados");


// 🟢 [NOVO - AULA 03] Configuração e Registro do OpenTelemetry (Tracing & Metrics)
builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService(AplicacaoMetricas.NomeServico))
    .WithTracing(tracing =>
    {
        tracing
            // Auto-instrumentação para requisições HTTP recebidas do ASP.NET Core
            .AddAspNetCoreInstrumentation()
            // Auto-instrumentação para chamadas HTTP de saída (HttpClient)
            .AddHttpClientInstrumentation()
            // Escuta a fonte de Spans customizados criada na nossa aplicação
            .AddSource(AplicacaoMetricas.NomeServico)
            // Exporta os dados de Tracing no Console (para fins didáticos em aula)
            .AddConsoleExporter();
    })
    .WithMetrics(metrics =>
    {
        metrics
            // Auto-instrumentação para métricas padrão do ASP.NET Core
            .AddAspNetCoreInstrumentation()
            // Escuta o Meter customizado de produtos
            .AddMeter(AplicacaoMetricas.NomeServico)
            // Exporta as medições no Console
            .AddConsoleExporter();
    });



// Constrói e inicializa a aplicação com as dependências e configurações registradas
var app = builder.Build();

// ============================================================================
// MIDDLEWARES (🟢 NOVO - AULA 02 / 🔹 MANTIDO DA AULA 01)
// ============================================================================
app.UseSerilogRequestLogging();                 
app.UseMiddleware<CorrelationIdMiddleware>();   

if (app.Environment.IsDevelopment())           // 🔹 [MANTIDO DA AULA 01]
{
    // Habilita geração do JSON do Swagger (apenas em Development)
    app.UseSwagger();
    // Habilita a interface visual interativa do Swagger UI (apenas em Development)
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();                      // 🔹 [MANTIDO DA AULA 01]

// ============================================================================
// ENDPOINT DE HEALTH CHECK (🟢 NOVO - AULA 02)
// ============================================================================
// Mapeia endpoint de verificação de saúde para monitoramento da aplicação
app.MapHealthChecks("/health");


// Verifica se o ambiente de execução atual é o de Desenvolvimento
if (app.Environment.IsDevelopment())
{
    // Habilita o middleware que gera o arquivo JSON do Swagger
    // Habilita geração do JSON do Swagger (apenas em Development)
    app.UseSwagger();

    // Habilita a interface visual interativa do Swagger UI no navegador
    // Habilita a interface visual interativa do Swagger UI (apenas em Development)
    app.UseSwaggerUI();
}

// Habilita o middleware para redirecionar requisições HTTP inseguras para HTTPS
app.UseHttpsRedirection();

// Mapeia o endpoint HTTP GET para consultar e retornar a lista de produtos
app.MapGet("/api/produtos", (IProdutoServico servico, ILogger<Program> logger) => // 🟢 [ALTERADO]: Injeção do ILogger
{
    logger.LogInformation("Buscando listagem completa de produtos."); 
    var produtos = servico.ListarTodos(); // 🔹 [MANTIDO DA AULA 01]
    return Results.Ok(produtos);         // 🔹 [MANTIDO DA AULA 01]
})
.WithName("ObterProdutos");



// Mapeia o endpoint HTTP GET com parâmetro de rota para consultar um produto por GUID
// GET /api/produtos/{id}
app.MapGet("/api/produtos/{id:guid}", (Guid id, IProdutoServico servico, ILogger<Program> logger) => // 🟢 [ALTERADO]: Injeção do ILogger
{
    logger.LogInformation("Buscando produto com ID: {ProdutoId}", id); 
    var produto = servico.BuscarPorId(id);

    if (produto is null)
    {
        logger.LogWarning("Produto com ID {ProdutoId} não foi encontrado.", id); 
        return Results.NotFound(new { mensagem = "Produto não encontrado." });
    }

    return Results.Ok(produto);
})
.WithName("ObterProdutoPorId");


// 🔄 [ALTERADO - AULA 03] Mapeia POST /api/produtos registrando Spans e Métricas Customizadas
app.MapPost("/api/produtos", (CriarProdutoRequest request, IProdutoServico servico, ILogger<Program> logger) =>
{
    // 🟢 Inicia um Span customizado via ActivitySource para rastreamento refinado
    using var activity = AplicacaoMetricas.ActivitySourceAplicacao.StartActivity("CriarProdutoEndpoint");
    activity?.SetTag("produto.nome", request.Nome);
    activity?.SetTag("produto.preco", request.Preco);

    try
    {
        logger.LogInformation("Tentando cadastrar produto: {NomeProduto}", request.Nome);
        var produtoCriado = servico.Criar(request.Nome, request.Preco, request.Estoque);

        // 🟢 Incrementa a métrica customizada de produtos cadastrados
        AplicacaoMetricas.ProdutosCriadosContador.Add(1,
            new KeyValuePair<string, object?>("status", "sucesso"));

        logger.LogInformation("Produto {ProdutoId} cadastrado com sucesso.", produtoCriado.Id);
        return Results.Created($"/api/produtos/{produtoCriado.Id}", produtoCriado);
    }
    catch (ArgumentException ex)
    {
        // 🟢 Registra a falha no Span da requisição e incrementa métrica de erro
        activity?.SetStatus(System.Diagnostics.ActivityStatusCode.Error, ex.Message);
        AplicacaoMetricas.ProdutosCriadosContador.Add(1,
            new KeyValuePair<string, object?>("status", "erro_validacao"));

        logger.LogError(ex, "Erro de validação ao cadastrar produto: {Mensagem}", ex.Message);
        return Results.BadRequest(new { erro = ex.Message });
    }
})
.WithName("CriarProduto");



// Inicia a execução do servidor web e escuta as requisições
app.Run();
