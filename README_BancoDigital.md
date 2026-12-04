# BancoDigital — API REST bancária

Projeto acadêmico desenvolvido com ASP.NET Core Web API (.NET 10), Entity Framework Core e MySQL 8.0.

## Funcionalidades

- CRUD de clientes e contas bancárias (corrente, poupança e empresarial).
- Consulta de saldo e extrato.
- Depósito, saque e transferência com registro de histórico.
- JWT demonstrativo para proteger operações de escrita.
- OpenAPI e Swagger UI.
- Frontend em HTML, CSS, JavaScript e Bootstrap, servido por `wwwroot`.

## Requisitos

- .NET SDK 10
- MySQL 8.0, para executar operações com persistência
- Ferramenta `dotnet-ef` 9.0.0 para trabalhar com as Migrations

## Configuração

No diretório do projeto:

```powershell
dotnet restore
dotnet user-secrets init
```

Configure a chave de desenvolvimento (32 caracteres ou mais) sem versioná-la:

```powershell
dotnet user-secrets set "Jwt:Key" "SUBSTITUA-POR-UMA-CHAVE-ALEATORIA-COM-32-OU-MAIS-CARACTERES"
```

Configure também a conexão local de desenvolvimento, substituindo usuário e senha:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "server=localhost;port=3306;database=banco_digital;user=SEU_USUARIO;password=SUA_SENHA"
```

O `appsettings.json` pode conter uma conexão padrão sem credenciais. Não coloque senhas ou chaves reais nesse arquivo se ele for versionado.

## Banco de dados

A Migration inicial é `CriandoBancoDigital`.

Gerar script SQL sem conectar ao MySQL:

```powershell
dotnet ef migrations script 0 CriandoBancoDigital --output Scripts\CriandoBancoDigital.sql
```

Quando houver um MySQL configurado e disponível, executar a Migration em um banco apropriado:

```powershell
dotnet ef database update
```

**Atenção:** esta etapa não foi executada/validada durante o desenvolvimento com o banco desligado. Revise a compatibilidade da Migration antes de aplicar em um banco com dados existentes.

## Executar

```powershell
dotnet build
dotnet run
```

Endereços de desenvolvimento (se a aplicação estiver configurada para a porta 5173):

- Frontend: http://localhost:5173/
- Swagger: http://localhost:5173/swagger
- OpenAPI: http://localhost:5173/openapi/v1.json

## Endpoints

| Método | Rota | Descrição | JWT |
|---|---|---|---|
| GET | `/api/Clientes` | Listar clientes | Não |
| GET | `/api/Clientes/{id}` | Buscar cliente | Não |
| POST | `/api/Clientes` | Cadastrar cliente | Sim |
| PUT | `/api/Clientes/{id}` | Atualizar cliente | Sim |
| DELETE | `/api/Clientes/{id}` | Excluir cliente | Sim |
| GET | `/api/Contas` | Listar contas | Não |
| GET | `/api/Contas/{id}` | Buscar conta | Não |
| POST | `/api/Contas` | Cadastrar conta | Sim |
| PUT | `/api/Contas/{id}` | Atualizar cadastro de conta | Sim |
| DELETE | `/api/Contas/{id}` | Excluir conta | Sim |
| GET | `/api/Operacoes/saldo/{idConta}` | Consultar saldo | Não |
| GET | `/api/Operacoes/extrato/{idConta}` | Consultar extrato | Não |
| POST | `/api/Operacoes/depositar` | Depositar | Sim |
| POST | `/api/Operacoes/sacar` | Sacar | Sim |
| POST | `/api/Operacoes/transferir` | Transferir | Sim |
| POST | `/api/Auth/gerar-token` | Emitir JWT demonstrativo somente em Development | Não |

A documentação da API também pode ser consultada no Swagger. As operações protegidas exigem `Authorization: Bearer <token>` com role `Editor`.

## Exemplos de requisição

Depósito:

```json
{ "idConta": 1, "valor": 100.00 }
```

Transferência:

```json
{ "idContaOrigem": 1, "idContaDestino": 2, "valor": 50.00 }
```

A coleção `BancoDigital.postman_collection.json` contém exemplos para todos os endpoints principais.

## Observações e limites

- A emissão de token em `/api/Auth/gerar-token` é apenas demonstrativa e não autentica usuários. Não usar esse desenho de autenticação em produção.
- A aplicação depende de MySQL acessível para as operações persistidas.
- A compilação e geração de Migration foram verificadas; a persistência, concorrência, integridade e integração ponta a ponta exigem testes com um banco real.
- Os dados das requisições da coleção Postman são exemplos: ajuste IDs e CPF conforme os registros presentes no banco.
