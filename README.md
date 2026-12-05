# Gerenciador de Tarefas

## Descrição da solução

O Gerenciador de Tarefas é uma API REST para cadastrar, consultar, editar e excluir tarefas. Cada tarefa tem título, descrição, data de criação e status. A aplicação cria a tarefa como pendente e oferece uma rota para mudar somente o status.

Você pode testar a API pelo Swagger, uma página que lista as operações disponíveis e permite enviar requisições pelo navegador.

## Tecnologias utilizadas

- **.NET 10 e C#** para desenvolver a aplicação.
- **ASP.NET Core** para criar a API e receber as requisições HTTP.
- **Entity Framework Core** para acessar o banco de dados.
- **SQLite** para salvar as tarefas em um arquivo local.
- **Swagger (Swashbuckle)** para visualizar e testar as rotas em desenvolvimento.

## Como executar o projeto

1. Instale o Git e o SDK do .NET 10. Use `dotnet --version` para conferir a versão do SDK.
2. Clone o repositório e entre na pasta. Se já tiver o projeto, abra o terminal na pasta que contém `GerenciadorDeTarefas.csproj` e siga para o próximo passo.

   ```bash
   git clone https://github.com/Dan1elJr/gerenciador-de-tarefas.git
   cd gerenciador-de-tarefas
   ```

3. Restaure os pacotes e inicie a API com o perfil `http`.

   ```bash
   dotnet restore
   dotnet run --launch-profile http
   ```

4. Com a aplicação rodando, abra o Swagger no navegador. Na primeira execução, a aplicação cria o arquivo `tarefas.db` e a tabela de tarefas. [Abrir Swagger](http://localhost:5238/swagger/index.html)

## Referência da API

O endereço local da API é `http://localhost:5238`. Nas rotas abaixo, troque `{id}` pelo número da tarefa. Por exemplo, `/api/tarefas/1` consulta a tarefa de ID `1`.

| Método | Rota | Operação | Resposta de sucesso |
| --- | --- | --- | --- |
| `POST` | `/api/tarefas` | Cadastra uma tarefa. | `201 Created` com a tarefa criada. |
| `GET` | `/api/tarefas` | Lista as tarefas. | `200 OK` com um array JSON. A lista vazia aparece como `[]`. |
| `GET` | `/api/tarefas/{id}` | Busca uma tarefa pelo ID. | `200 OK` com a tarefa. |
| `PUT` | `/api/tarefas/{id}` | Atualiza título, descrição e status. | `204 No Content` com o corpo vazio. |
| `PATCH` | `/api/tarefas/{id}/status` | Atualiza somente o status. | `204 No Content` com o corpo vazio. |
| `DELETE` | `/api/tarefas/{id}` | Exclui uma tarefa. | `204 No Content` com o corpo vazio. |

As operações que enviam JSON usam `Content-Type: application/json`. As consultas (`GET`) e a exclusão (`DELETE`) são feitas sem corpo. A API retorna `400 Bad Request` para dados inválidos e `404 Not Found` quando o ID informado é válido, mas a tarefa não existe.

## Exemplos JSON para teste

No Swagger, expanda a rota, clique em **Try it out**, preencha o ID quando a tela pedir, cole o JSON no campo do corpo da requisição e clique em **Execute**. Em cada teste, confira o código HTTP e o corpo da resposta.

### 1. Cadastrar uma tarefa

Use `POST /api/tarefas`. Informe o título (até 150 caracteres) e a descrição (até 500 caracteres).

```json
{
  "titulo": "Conferir estoque",
  "descricao": "Contar os produtos da prateleira A."
}
```

A resposta `201 Created` traz a tarefa cadastrada. O banco gera o ID, a aplicação registra a data e o status começa como `Pendente`. O ID e a data abaixo são exemplos. Use o ID que o Swagger devolver nos próximos passos.

```json
{
  "id": 1,
  "titulo": "Conferir estoque",
  "descricao": "Contar os produtos da prateleira A.",
  "dataCriacao": "2026-12-05T14:30:00Z",
  "status": "Pendente"
}
```

### 2. Atualizar os dados da tarefa

Use `PUT /api/tarefas/{id}`. Informe o título, a descrição e o status desejados. O ID vai na URL.

```json
{
  "titulo": "Conferir estoque da loja",
  "descricao": "Contar os produtos das prateleiras A e B.",
  "status": "EmAndamento"
}
```

### 3. Atualizar somente o status

Use `PATCH /api/tarefas/{id}/status`. Os valores de status são `Pendente`, `EmAndamento` e `Concluida`. Copie a grafia do JSON ao testar.

```json
{
  "status": "Concluida"
}
```

Consulte `GET /api/tarefas/{id}` para conferir o título, a descrição e o novo status.

### 4. Testar uma validação

Envie o JSON abaixo na rota `PATCH /api/tarefas/{id}/status`. A API deve retornar `400 Bad Request` porque `Cancelada` está fora da lista de status aceitos.

```json
{
  "status": "Cancelada"
}
```

### 5. Excluir a tarefa

Execute `DELETE /api/tarefas/{id}` e confira o `204 No Content`. Em seguida, consulte o mesmo ID pelo `GET`. A consulta deve retornar `404 Not Found`.

## Modelo de dados

Pense no banco como uma planilha. A tabela `tarefa` guarda uma tarefa por linha, e cada coluna guarda uma informação. O `id` é o número que identifica a tarefa, mesmo quando duas tarefas têm o mesmo título.

O diagrama mostra a entidade `Tarefa` e os tipos usados no código. O campo `Status` usa o enum `StatusTarefa`, com os valores `Pendente`, `EmAndamento` e `Concluida`. A entidade é gravada na tabela `tarefa`, sem relacionamentos com outras tabelas.

```mermaid
erDiagram
    Tarefa {
        int Id PK
        string Titulo
        string Descricao
        DateTime DataCriacao
        StatusTarefa Status "enum"
    }
```

| Coluna no SQLite | Campo no JSON | O que representa |
| --- | --- | --- |
| `id` | `id` | Número único gerado pelo banco. No diagrama, `PK` significa chave primária. |
| `titulo` | `titulo` | Nome curto da tarefa, com até 150 caracteres. |
| `descricao` | `descricao` | Detalhes do que precisa ser feito, com até 500 caracteres. |
| `data_criacao` | `dataCriacao` | Data e hora em UTC, definidas no cadastro. |
| `status` | `status` | Valor do enum `StatusTarefa`. O SQLite guarda o número correspondente e a API usa o nome no JSON. `0` é `Pendente`, `1` é `EmAndamento` e `2` é `Concluida`. |

## Estrutura do projeto

### Modelo das camadas da aplicação

O diagrama mostra como uma requisição enviada pelo Swagger chega ao banco. Cada seta indica o próximo componente chamado.

```mermaid
flowchart TD
    Cliente["Cliente HTTP, como o Swagger"] --> Controlador["ControladorDeTarefas · recebe a requisição"]
    Controlador --> Servico["ServicosDeTarefas · valida os dados"]
    Servico -->|IRepositorioDeTarefas| Repositorio["RepositorioDeTarefas · consulta e grava tarefas"]
    Repositorio --> Contexto["TarefasContext · Entity Framework Core"]
    Contexto --> Banco[("SQLite · tarefas.db")]
```

Por exemplo, em `PATCH /api/tarefas/1/status`, o controlador recebe o ID `1` e o novo status. O serviço valida esses dados e chama a operação definida na interface `IRepositorioDeTarefas`. O repositório usa `TarefasContext` para alterar o status no SQLite. O resultado volta pelo serviço, e o controlador responde `204 No Content` se a tarefa foi atualizada ou `404 Not Found` se ela não existe.

### Pastas e arquivos

| Pasta ou arquivo | Responsabilidade |
| --- | --- |
| `Controllers/` | O `ControladorDeTarefas` recebe as requisições e devolve as respostas HTTP. |
| `Services/` | `ServicosDeTarefas` aplica as validações e chama o repositório. |
| `Repositories/` | `RepositorioDeTarefas` consulta e grava os dados. A pasta `Interfaces/` contém o contrato `IRepositorioDeTarefas`. |
| `Data/` | `TarefasContext` configura o modelo de dados do Entity Framework Core. |
| `Models/` | Contém a classe `Tarefa` e o enum `StatusTarefa`. |
| `Program.cs` | Registra os serviços e configura o SQLite, as rotas e o Swagger. |
| `appsettings.json` | Define a conexão com o banco SQLite e as configurações de log. |

## Decisões técnicas

- O controlador cuida das requisições HTTP, o serviço valida os dados da tarefa e o repositório concentra as operações no banco. O serviço recebe o repositório pela interface `IRepositorioDeTarefas` por injeção de dependência.
- O SQLite guarda os dados no arquivo `tarefas.db`, o que facilita a execução local. A aplicação usa `EnsureCreatedAsync()` para criar o esquema inicial.
- A rota `PATCH` recebe o ID pela URL e o novo status no corpo. Isso permite atualizar o status sem reenviar o título e a descrição.
- O status é um enum, ou seja, uma lista de valores definidos no código. A API devolve os nomes como texto no JSON para facilitar a leitura.

## Melhorias futuras

- Criar testes para os serviços, para as rotas da API e para a gravação no SQLite.
- Incluir prazo e prioridade para facilitar a organização das tarefas.
