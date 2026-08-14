// Importa utilitários de diagnósticos nativos do .NET para métricas e tracing
using System.Diagnostics;
using System.Diagnostics.Metrics;

// Declara o namespace para os componentes de observabilidade da infraestrutura
namespace AulasCSharp.Infraestrutura.Observabilidade;

// 🟢 [NOVO - AULA 03] Classe centralizadora de Métricas Customizadas e Traces da aplicação
public static class AplicacaoMetricas
{
    // Define o nome do serviço utilizado para identificação no OpenTelemetry
    public const string NomeServico = "AulasCSharp.API";

    // 🟢 Inicializa o Meter nativo do .NET para registro de métricas customizadas
    public static readonly Meter MeterAplicacao = new(NomeServico, "1.0.0");

    // 🟢 Cria um Contador (Counter) para registrar o total de produtos cadastrados na API
    public static readonly Counter<long> ProdutosCriadosContador =
        MeterAplicacao.CreateCounter<long>(
            name: "produtos_criados_total",
            unit: "{produtos}",
            description: "Contagem total de produtos cadastrados com sucesso na API");

    // 🟢 Inicializa o ActivitySource para criação de Spans manuais de Tracing Distribuído
    public static readonly ActivitySource ActivitySourceAplicacao = new(NomeServico);
}

