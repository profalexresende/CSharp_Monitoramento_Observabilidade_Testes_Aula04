# 🚀 C# API: Health Checks & Logging Estruturado com Serilog (Aula 02)

[![NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp)](https://docs.microsoft.com/dotnet/csharp/)
[![Visual Studio](https://img.shields.io/badge/Visual_Studio_2026-5C2D91?style=for-the-badge&logo=visual-studio)](https://visualstudio.microsoft.com/)
[![Serilog](https://img.shields.io/badge/Serilog-Structured_Logging-007ACC?style=for-the-badge)](https://serilog.net/)
[![Health Checks](https://img.shields.io/badge/Health_Checks-Diagnostics-4CAF50?style=for-the-badge)](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/health-checks)

---

## 📌 Contexto da Disciplina

Este repositório faz parte da disciplina voltada para:
* 📊 **Implementação de Monitoramento e Observabilidade em APIs .NET**
* 🧪 **Implementação de Testes Automatizados – Padrão AAA (Arrange, Act, Assert)**

> **AULA 02:** Dando continuidade à arquitetura base construída na Aula 01, neste segundo encontro evoluímos nossa Minimal API adicionando mecanismos reais de **diagnóstico de infraestrutura (Health Checks)** e **logging estruturado corporativo com Serilog**. Implementamos também o padrão de rastreabilidade de requisições por meio de **Correlation ID** (`X-Correlation-ID`), garantindo a rastreabilidade ponta a ponta dos logs.

---

## 🎯 Objetivos da Aula 02

Nesta aula, os objetivos práticos e acadêmicos foram:

- [x] **Diagnóstico & Health Checks:** Configurar a infraestrutura nativa do ASP.NET Core para expor o endpoint de saúde `/health`.
- [x] **Custom Health Check:** Criar a classe `BancoDadosHealthCheck` implementando `IHealthCheck` para simular verificações ativas de dependências externas.
- [x] **Logging Estruturado com Serilog:** Substituir o provedor de log padrão pelo **Serilog**, configurando múltiplos destinos de saída (*Sinks*: Console e Arquivo com rotação diária).
- [x] **Rastreabilidade (Correlation ID):** Criar e registrar o `CorrelationIdMiddleware` para injetar o parâmetro `X-Correlation-ID` no `LogContext` do Serilog a cada requisição HTTP.
- [x] **Instrumentação de Endpoints:** Injetar `ILogger<Program>` nas rotas RESTful para registrar eventos de informação, avisos e exceções de validação de negócio.
- [x] **Roteiro de Validação Prática:** Executar testes em sala observando respostas HTTP `200 OK` (Healthy), `503 Service Unavailable` (Unhealthy) e a gravação física dos arquivos de log.

---

## 🛠️ Tecnologias & Pacotes Utilizados

* **C# / .NET 10.0**
* **ASP.NET Core Minimal APIs & Swagger**
* **Microsoft.Extensions.Diagnostics.HealthChecks** *(Engine nativa de verificação de diagnóstico)*
* **Serilog.AspNetCore** *(Provedor e integração com ASP.NET Core)*
* **Serilog.Sinks.Console** *(Formatador e renderizador de logs no terminal/console)*
* **Serilog.Sinks.File** *(Gravador de logs estruturados em arquivos de disco locais)*

---

## 🏗️ Arquitetura e Estrutura do Projeto

A solução mantém a separação em camadas em português, recebendo novas classes de middleware e infraestrutura de diagnóstico:

```text
AulasCSharp/
├── AulasCSharp.sln
└── src/
    └── AulasCSharp/
        ├── Properties/
        │   └── launchSettings.json            [🔹 MANTIDO DA AULA 01]
        ├── Dominio/
        │   ├── Entidades/
        │   │   └── Produto.cs                [🔹 MANTIDO DA AULA 01]
        │   └── Interfaces/
        │       └── IProdutoRepositorio.cs    [🔹 MANTIDO DA AULA 01]
        ├── Infraestrutura/
        │   ├── Health/
        │   │   └── BancoDadosHealthCheck.cs  [🟢 NOVO - AULA 02] (IHealthCheck)
        │   └── Repositorios/
        │       └── ProdutoRepositorio.cs     [🔹 MANTIDO DA AULA 01]
        ├── Aplicacao/
        │   ├── Dtos/
        │   │   └── CriarProdutoRequest.cs    [🔹 MANTIDO DA AULA 01]
        │   ├── Middlewares/
        │   │   └── CorrelationIdMiddleware.cs[🟢 NOVO - AULA 02] (Gestão de X-Correlation-ID)
        │   └── Servicos/
        │       ├── IProdutoServico.cs        [🔹 MANTIDO DA AULA 01]
        │       └── ProdutoServico.cs         [🔹 MANTIDO DA AULA 01]
        ├── Program.cs                        [🔄 ALTERADO - AULA 02] (Serilog + Health Checks)
        └── AulasCSharp.csproj                [🔄 ALTERADO - AULA 02] (Novos pacotes NuGet)
```

> **Legenda:**
> * 🔹 **[MANTIDO DA AULA 01]:** Estrutura ou arquivo idêntico ao construído no primeiro encontro.
> * 🟢 **[NOVO - AULA 02]:** Componente criado especificamente nesta aula.
> * 🔄 **[ALTERADO - AULA 02]:** Arquivo existente que recebeu atualizações e novas configurações.

---

## ⚙️ Setup de Pacotes NuGet (Comandos Terminal)

Caso precise adicionar as dependências manualmente via linha de comando (.NET CLI):

```bash
# Navegar até a pasta do projeto Web API
cd src/AulasCSharp

# 1. Instalar pacote nativo para diagnóstico e Health Checks
dotnet add package Microsoft.Extensions.Diagnostics.HealthChecks

# 2. Instalar o Serilog e sua integração com ASP.NET Core
dotnet add package Serilog.AspNetCore

# 3. Instalar os Sinks para envio de logs ao Console e para Arquivos locais
dotnet add package Serilog.Sinks.Console
dotnet add package Serilog.Sinks.File
```

---

## 🔗 Endpoints da Minimal API

| Método | Rota | Descrição | Status de Resposta Esperados |
| :--- | :--- | :--- | :--- |
| `GET` | `/health` | Diagnostic Endpoint de Saúde da Aplicação | `200 OK` (Healthy) / `503 Service Unavailable` (Unhealthy) |
| `GET` | `/api/produtos` | Lista produtos cadastrados (com log de consulta) | `200 OK` |
| `GET` | `/api/produtos/{id}` | Busca produto por ID GUID (com log de busca e alerta) | `200 OK` / `404 Not Found` |
| `POST` | `/api/produtos` | Cadastra novo produto (com log estruturado e erro) | `201 Created` / `400 Bad Request` |

> **Observação:** Todas as requisições processadas pela API recebem e/ou geram automaticamente o cabeçalho HTTP `X-Correlation-ID` na resposta, vinculando as operações ao log do sistema.

---

## 🧪 Roteiro de Validação Prática em Sala

Para testar todos os cenários de observabilidade e diagnósticos construídos na Aula 02:

### 1. Teste de Diagnóstico Recomendado (Health Check - Sucesso)
* Execute a API pressionando **`F5`** no Visual Studio.
* Abra o navegador e acesse: `https://localhost:7290/health`
* **Resultado Esperado:** Retorno do texto puro `Healthy` com código HTTP `200 OK`.

### 2. Teste de Diagnóstico em Cenário de Falha (Simulação Unhealthy)
* No arquivo `Infraestrutura/Health/BancoDadosHealthCheck.cs`, altere temporariamente a linha de verificação para forçar uma falha:
  ```csharp
  // Altere de:
  bool conexaoOk = _random.Next(1, 10) > 1;
  // Para:
  bool conexaoOk = false;
  ```
* Recarregue a página `https://localhost:7290/health`.
* **Resultado Esperado:** Retorno do texto `Unhealthy` e código HTTP automaticamente alterado pelo ASP.NET Core para **`503 Service Unavailable`**.

### 3. Inspeção de Logs no Console (Kestrel Output)
* Acesse a interface gráfica do Swagger (`https://localhost:7290/swagger`).
* Execute o endpoint `GET /api/produtos`.
* Observe a janela de Console preta do Kestrel em segundo plano (ou a janela *Exibir -> Saída -> Servidor Web do ASP.NET Core* no Visual Studio).
* **Resultado Esperado:** Exibição da mensagem formatada no terminal incluindo o Timestamp, nível `INF`, Correlation ID formatado em GUID e a mensagem de log:
  ```text
  [19:45:10 INF] [d3b07384d113edec] Buscando listagem completa de produtos.
  ```

### 4. Teste de Log de Erro com Tracing de Exceção
* No Swagger, execute a requisição `POST /api/produtos` enviando um valor inválido de preço (ex: `-50.00`).
* A API retornará `HTTP 400 Bad Request`.
* Verifique o Console.
* **Resultado Esperado:** Log formatado em nível de erro (`ERR`) contendo o objeto de exceção `ArgumentException` e a mensagem de validação capturada pelo Serilog.

### 5. Inspeção dos Arquivos de Log Persistidos em Disco
* Abra o Gerenciador de Arquivos/Solution Explorer do Visual Studio.
* Navegue até a pasta `src/AulasCSharp/logs/` gerada automaticamente na raiz da aplicação.
* Abra o arquivo `app-YYYYMMDD.log`.
* **Resultado Esperado:** Histórico completo de eventos persistido de forma permanente com rotação diária.

---

## 🔮 Próximos Passos (Evolução do Curso)

- [x] **Aula 01:** Setup da Solução, Arquitetura em Camadas e Minimal APIs.
- [x] **Aula 02:** Health Checks e Logging Estruturado com Serilog e Correlation ID.
- [ ] **Aula 03:** Observabilidade com OpenTelemetry (Métricas Customizadas, Tracing Distribuído e Grafana/Jaeger).
- [ ] **Aula 04:** Suíte de Testes Unitários automatizados em xUnit e Moq seguindo o **Padrão AAA (Arrange, Act, Assert)**.

---

## 🔗 Repositórios Relacionados

* 📦 **Aula 01:** [CSharp_Monitoramento_Observabilidade_Testes_Aula01](https://github.com/profalexresende/CSharp_Monitoramento_Observabilidade_Testes_Aula01.git)
* 📦 **Aula 02:** [CSharp_Monitoramento_Observabilidade_Testes_Aula02](https://github.com/profalexresende/CSharp_Monitoramento_Observabilidade_Testes_Aula02.git)

---

## 📝 Licença e Uso Didático

Material desenvolvido para fins exclusivamente educacionais. Fique à vontade para clonar, explorar e utilizar como referência nos estudos de .NET!
