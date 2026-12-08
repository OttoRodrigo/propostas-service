# propostas-service

## Responsabilidade do serviço

O `propostas-service` calcula o score de crédito de cada cliente cadastrado e gera a proposta correspondente. Ele consome o evento `ClienteCadastrado` da fila `propostas-cliente-cadastrado`, grava a proposta no banco `propostas_db` (PostgreSQL), publica o evento `PropostaGerada` e expõe a consulta `GET /api/v1/propostas/{clienteId}`. O serviço faz parte de um fluxo de três serviços (`clientes-service`, `propostas-service` e `cartoes-service`) descrito no fluxograma abaixo.

## Fluxograma

![Fluxograma da solução](docs/fluxograma.png)

O arquivo editável está em [`docs/fluxograma.drawio`](docs/fluxograma.drawio) (abra em https://app.diagrams.net). A imagem acima é a exportação do mesmo diagrama.

## Pré-requisitos

| Ferramenta | Versão | Observação |
|---|---|---|
| SDK .NET | 10.0 | Versão usada: 10.0.404 (`dotnet --version`). |
| PostgreSQL | 18 (obrigatória) | Porta **5433** neste ambiente (a 5432 está ocupada pelo PostgreSQL 17). |
| RabbitMQ Server + Erlang/OTP | RabbitMQ 3.13 com Erlang/OTP compatível | Plugin `rabbitmq_management` habilitado (painel em http://localhost:15672). |

A instalação nativa do PostgreSQL e do RabbitMQ, o script `infra/init-db.sql` (que cria `propostas_db`) e a verificação dos serviços do Windows estão no README do `clientes-service`. Este README assume que essa infraestrutura já está ativa.

## Execução local

1. Confirme que PostgreSQL e RabbitMQ estão ativos e que o banco `propostas_db` existe:

   ```powershell
   Get-Service postgresql*, RabbitMQ
   Test-NetConnection localhost -Port 5433
   Test-NetConnection localhost -Port 5672
   ```

2. Crie a configuração local a partir do exemplo (o arquivo `appsettings.Development.json` está no `.gitignore` e não deve ser versionado):

   ```powershell
   Copy-Item src/Propostas.Api/appsettings.Development.json.example src/Propostas.Api/appsettings.Development.json
   ```

3. Edite `src/Propostas.Api/appsettings.Development.json` e troque `<usuario>` e `<senha>` pelas credenciais do seu PostgreSQL e do seu RabbitMQ. Como alternativa, use variáveis de ambiente (veja a tabela abaixo), por exemplo na sessão atual:

   ```powershell
   $env:ConnectionStrings__Postgres = "Host=localhost;Port=5433;Database=propostas_db;Username=<usuario>;Password=<senha>"
   $env:RabbitMq__Username = "<usuario-rabbitmq>"
   $env:RabbitMq__Password = "<senha-rabbitmq>"
   ```

4. Compile a solução:

   ```powershell
   dotnet build
   ```

5. Inicie a API. No ambiente `Development` as migrations do EF Core são aplicadas automaticamente na inicialização:

   ```powershell
   $env:ASPNETCORE_ENVIRONMENT = "Development"
   $env:ASPNETCORE_URLS = "http://localhost:5002"
   dotnet run --project src/Propostas.Api --no-launch-profile
   ```

6. Em outro terminal, verifique que o serviço responde. Um cliente sem proposta retorna `404`, o que confirma que a API e o banco estão ativos:

   ```powershell
   Invoke-WebRequest http://localhost:5002/api/v1/propostas/00000000-0000-0000-0000-000000000001 -SkipHttpErrorCheck | Select-Object StatusCode
   ```

   O Swagger fica em http://localhost:5002/swagger. O `launchSettings.json` usa outra porta, por isso a API é iniciada com `--no-launch-profile` e a porta 5002 vem de `ASPNETCORE_URLS`.

## Variáveis de ambiente

O serviço usa a configuração do ASP.NET Core. Em variáveis de ambiente, `:` é escrito como `__`. Os valores abaixo são exemplos; nenhum é um segredo real.

| Variável | Finalidade | Obrigatória | Exemplo |
|---|---|---|---|
| `ConnectionStrings__Postgres` | Connection string do banco `propostas_db`. | Sim | `Host=localhost;Port=5433;Database=propostas_db;Username=<usuario>;Password=<senha>` |
| `RabbitMq__Host` | Host do RabbitMQ. | Não (padrão `localhost`) | `localhost` |
| `RabbitMq__Username` | Usuário de conexão ao RabbitMQ. | Sim | `<usuario-rabbitmq>` |
| `RabbitMq__Password` | Senha do usuário do RabbitMQ. | Sim | `<senha-rabbitmq>` |
| `ASPNETCORE_ENVIRONMENT` | Ambiente da aplicação. Em `Development` aplica as migrations ao iniciar. | Não | `Development` |
| `ASPNETCORE_URLS` | URL de escuta. Fixa a porta (use `http://localhost:5002`). | Não | `http://localhost:5002` |

Se `ConnectionStrings__Postgres`, `RabbitMq__Username` ou `RabbitMq__Password` estiverem ausentes, o serviço falha na inicialização com `InvalidOperationException`.

## Endpoints

### GET /api/v1/propostas/{clienteId}

Consulta a proposta gerada para o cliente. O `clienteId` é o `id` devolvido pelo `clientes-service` no cadastro.

Requisição:

```powershell
Invoke-RestMethod http://localhost:5002/api/v1/propostas/3f2b8c1e-5d4a-4b7e-9a10-2c6f1e8d7a55
```

Resposta de sucesso (`200 OK`):

```json
{
  "clienteId": "3f2b8c1e-5d4a-4b7e-9a10-2c6f1e8d7a55",
  "score": 612,
  "status": "Aprovado",
  "limitePorCartao": 5000.00,
  "quantidadeCartoes": 2
}
```

Resposta de erro (`404 Not Found`, proposta inexistente ou ainda não processada):

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Nao encontrado",
  "status": 404,
  "detail": "Proposta nao encontrada."
}
```

Este endpoint não recebe corpo, então não há erro de validação de campos. A rota exige que `clienteId` seja um GUID (`{clienteId:guid}`); um valor que não seja GUID não casa com a rota e retorna `404` sem corpo.

Outros erros: `503 Service Unavailable` (ProblemDetails) quando o banco está inacessível e `500` (ProblemDetails) para falhas inesperadas.

## Eventos

| Evento | Direção | Fila ou exchange | Observação |
|---|---|---|---|
| `ClienteCadastrado` | Consumido | Fila `propostas-cliente-cadastrado` | DLQ: `propostas-cliente-cadastrado_error`. Publicado pelo `clientes-service`. |
| `PropostaGerada` | Publicado | Exchange `Credito.Contratos:PropostaGerada` | Consumido pelo `cartoes-service` na fila `cartoes-proposta-gerada`. |

Payload consumido (`ClienteCadastrado`):

```json
{
  "clienteId": "3f2b8c1e-5d4a-4b7e-9a10-2c6f1e8d7a55",
  "nome": "Maria Silva",
  "cpf": "52998224725",
  "email": "maria@exemplo.com"
}
```

Payload publicado (`PropostaGerada`):

```json
{
  "clienteId": "3f2b8c1e-5d4a-4b7e-9a10-2c6f1e8d7a55",
  "score": 612,
  "status": "Aprovado",
  "limitePorCartao": 5000.00,
  "quantidadeCartoes": 2
}
```

O MassTransit envia cada payload dentro de um envelope. Os contratos são records do namespace `Credito.Contratos`, mantidos em `src/Propostas.Infrastructure/Mensageria/Contratos/`. Cada serviço tem sua própria cópia; a desserialização casa por nome de propriedade e a exchange é nomeada por `Namespace:NomeDoTipo`. Por isso o namespace e o nome do record precisam ser iguais em todos os serviços, e alterar um contrato exige atualizar todas as cópias. Propriedades opcionais novas são compatíveis, pois campos desconhecidos são ignorados.

## Decisões técnicas

- **MassTransit/RabbitMQ.** A comunicação entre os serviços é assíncrona por eventos, o que desacopla o cálculo da proposta do cadastro. O MassTransit fornece retry, DLQ e outbox prontos, e a fila `propostas-cliente-cadastrado` é durável: com o serviço parado, as mensagens ficam retidas e são entregues na volta.
- **PostgreSQL com EF Core.** Cada serviço tem seu próprio banco (`propostas_db`). O EF Core com Npgsql fornece migrations versionadas (`src/Propostas.Infrastructure/Migrations`), aplicadas automaticamente em `Development`. `Propostas.ClienteId` tem índice único.
- **Outbox transacional.** A proposta e o evento `PropostaGerada` são gravados na mesma transação (outbox do MassTransit com EF Core) e entregues ao RabbitMQ em segundo plano. Sem isso, uma falha entre gravar e publicar perderia o evento, pois a retentativa encontraria a proposta já existente.
- **Retry.** O consumidor usa `UseMessageRetry` com 3 retentativas após a primeira execução, em intervalos de 1 s, 2 s e 4 s. Isso absorve falhas transitórias (por exemplo, banco indisponível por alguns segundos) sem intervenção manual.
- **DLQ.** Se as 3 retentativas falharem, o MassTransit move a mensagem para a fila `propostas-cliente-cadastrado_error`, preservando o corpo original e a exceção nos headers. A mensagem não é reentregue automaticamente e permanece lá até intervenção manual.
- **Idempotência.** Antes de calcular, o handler verifica se já existe proposta para o `ClienteId` e, se existir, conclui sem publicar de novo. O índice único em `ClienteId` cobre a corrida e o inbox do MassTransit descarta reentrega do mesmo `MessageId`. Reprocessar a mesma mensagem não cria outra proposta nem outro `PropostaGerada`.
- **Premissas de score.** O enunciado não define a fórmula nem a origem dos dados, então o projeto adota as regras abaixo. Em produção, os `DadosScore` viriam de um serviço externo (bureau de crédito), consumido por um cliente HTTP com timeout e retry no lugar do provedor simulado.

### Fórmula do score

```text
score = min(RendaMensal ÷ 20, 500)
      + min(TempoRelacionamentoMeses × 3, 300)
      + (200 − QuantidadeAtrasos × 50)
```

A divisão é inteira. As parcelas ficam em 0..500, 0..300 e 0..200, então o score fica sempre entre 0 e 1000. `RendaMensal` ou `TempoRelacionamentoMeses` negativos, ou `QuantidadeAtrasos` fora de 0..4, lançam `ArgumentOutOfRangeException`, que segue o caminho de retry e DLQ. A `CalculadoraScore` é pura e determinística.

### Faixas

| Score | Status | Limite por cartão | Cartões |
|---|---|---|---|
| 0 a 100 | Negado | R$ 0,00 | 0 |
| 101 a 500 | Aprovado | R$ 1.000,00 | 1 |
| 501 a 1000 | Aprovado | R$ 5.000,00 | 2 |

### DadosScore simulados

O `ProvedorDadosScoreSimulado` deriva os dados dos dígitos `d1..d11` do CPF, de forma determinística e sem chamada de rede:

| Campo | Derivação | Intervalo |
|---|---|---|
| `RendaMensal` | `1000 + (d1 + … + d11) × 100` | 1000 a 10900 |
| `TempoRelacionamentoMeses` | `d10 × 12 + d11` | 0 a 119 |
| `QuantidadeAtrasos` | `d1 mod 5` | 0 a 4 |

Exemplos (CPFs com dígitos verificadores válidos):

| CPF | Soma dos dígitos | Renda → parcela | Tempo → parcela | Atrasos → parcela | Score | Resultado |
|---|---|---|---|---|---|---|
| `52998224725` | 55 | 6500 → 325 | 29 → 87 | 0 → 200 | **612** | Aprovado, R$ 5.000,00, 2 cartões |
| `12345678909` | 54 | 6400 → 320 | 9 → 27 | 1 → 150 | **497** | Aprovado, R$ 1.000,00, 1 cartão |

Com o provedor simulado, o menor score possível é 70 (CPF `40000000000`, que não passa na validação de dígitos verificadores do `clientes-service`), e o score 0 só é alcançável chamando a `CalculadoraScore` diretamente. Os testes cobrem os limites de faixa 0, 100, 101, 500, 501 e 1000.

## Testes

A partir da raiz do repositório:

```powershell
dotnet test
```

Resultado esperado: código de saída 0, 0 falhos e 0 ignorados. Na última execução: `Aprovado! – Com falha: 0, Aprovado: 37, Ignorado: 0, Total: 37`. Os testes cobrem a fórmula e as faixas do score, o provedor simulado, os handlers (incluindo idempotência) e o endpoint de consulta, e não exigem PostgreSQL nem RabbitMQ ativos.

## Inspecionar filas e DLQ no RabbitMQ

1. Abra http://localhost:15672 e entre com o usuário do RabbitMQ (por exemplo `<usuario-rabbitmq>`; o usuário padrão de instalação é `guest`, que só funciona a partir de `localhost`) e a senha que você definiu.
2. Abra a aba **Queues and Streams**. As filas deste serviço são:
   - `propostas-cliente-cadastrado`: fila de entrada. A coluna **Ready** deve voltar a 0 em poucos segundos.
   - `propostas-cliente-cadastrado_error`: a DLQ, onde ficam as mensagens mortas.
3. Clique em `propostas-cliente-cadastrado_error`, abra **Get messages**, escolha `Ack mode: Nack message requeue true` e clique em **Get Message(s)**. O corpo é o JSON original e os headers `MT-Fault-*` trazem a exceção e a mensagem de erro.
4. Para reprocessar, corrija a causa e use **Move messages** (shovel) na DLQ de volta para a fila `propostas-cliente-cadastrado`, ou publique a mensagem de novo.
5. A fila `cartoes-proposta-gerada`, que recebe o `PropostaGerada` publicado por este serviço, é do `cartoes-service`.

## Próximos passos

Itens ainda não implementados, que podem ser a evolução do serviço:

- Health checks (`/health`) para banco e broker.
- Correlation id nas requisições e logging estruturado.
- `Dockerfile`, `docker-compose` e pipeline de CI.
- Testes de integração com Testcontainers.
- Fixar as versões dos pacotes NuGet.
- O evento `ClienteCadastrado` carrega nome, CPF e e-mail pelo broker. São dados pessoais; em produção, avaliar minimização ou criptografia desses campos.
- O Swagger fica ativo em todos os ambientes, e as migrations automáticas rodam só em `Development`.
