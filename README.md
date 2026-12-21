# Cone Nobre — Documentação da API

## 1. Visão geral

O Cone Nobre é uma aplicação web destinada à divulgação e comercialização de cones recheados, bebidas e combos. A plataforma disponibiliza um catálogo público, funcionalidades para clientes autenticados e recursos administrativos para gerenciamento da operação.

A solução é composta por três partes principais:

- **Frontend:** aplicação desenvolvida em Angular, responsável pela interface, navegação e comunicação com a API.
- **Backend:** API REST desenvolvida em C# com ASP.NET Core, responsável pela autenticação, aplicação das regras de negócio e acesso aos dados.
- **Banco de dados:** PostgreSQL, acessado por meio do Entity Framework Core e do provedor Npgsql.

O armazenamento de imagens de produtos e combos utiliza o Supabase Storage.

## 2. Tecnologias utilizadas

### Backend
- C# e .NET 10 / ASP.NET Core Web API;
- Entity Framework Core e Npgsql;
- PostgreSQL;
- autenticação e autorização com JWT Bearer;
- Swagger / Swashbuckle;
- `HttpClient` para comunicação com serviços externos;
- Supabase Storage para armazenamento de imagens;
- Brevo API para envio de e-mails de recuperação de senha;
- OpenStreetMap Nominatim para geocodificação de endereços;
- OSRM para cálculo de distância por rota.

### Frontend
- Angular 19.2 e TypeScript;
- Angular Router, Forms e HttpClient;
- RxJS;
- Bootstrap 5.3.9;
- Font Awesome 7.3.1;
- Zone.js.

## 3. Estrutura dos projetos

### Backend — `DesafioSprint03_Web`

| Diretório/arquivo | Responsabilidade |
|---|---|
| `Controllers/` | Definição dos endpoints HTTP. |
| `Services/` | Regras de negócio e integrações externas. |
| `Repositories/` | Operações de acesso e persistência de dados. |
| `Models/` | Entidades da aplicação. |
| `DTOs/` | Objetos utilizados na entrada e saída de dados. |
| `Data/` | Contexto do Entity Framework Core (`AppDbContext`). |
| `Migrations/` | Histórico de alterações do esquema do banco de dados. |
| `Validations/` | Validações específicas da aplicação. |
| `Program.cs` | Configuração de serviços, autenticação, CORS, Swagger e pipeline HTTP. |

A arquitetura separa as responsabilidades entre controllers, services e repositories. Os controllers recebem as requisições, os serviços executam as regras de negócio e os repositórios realizam as operações de persistência.

### Frontend — `LanchonetSprint`

A aplicação Angular organiza páginas, serviços de comunicação HTTP, guards de autenticação e autorização, rotas e recursos visuais em diretórios próprios dentro de `src/`.

## 4. Funcionalidades

### Área pública
- Página inicial;
- página institucional “Quem Somos”;
- consulta ao cardápio;
- cadastro e autenticação de clientes;
- páginas informativas e de privacidade;
- fluxo de recuperação e redefinição de senha.

### Área do cliente
- consulta ao cardápio;
- inclusão e gerenciamento de itens no carrinho;
- preenchimento de endereço para entrega;
- cálculo da taxa de entrega;
- criação e acompanhamento de pedidos;
- consulta e atualização de dados do perfil;
- seleção de foto de perfil.

### Área administrativa
- painel administrativo;
- gerenciamento de produtos;
- gerenciamento de combos e seus itens;
- consulta e atualização de pedidos;
- consulta e gerenciamento de usuários;
- gerenciamento de administradores;
- gerenciamento do perfil administrativo.

## 5. Regras de negócio

As regras abaixo descrevem o comportamento implementado na versão documentada:

1. O cadastro público cria uma conta com perfil de cliente.
2. As senhas são armazenadas utilizando hash por meio de `PasswordHasher<Usuario>`.
3. A autenticação utiliza tokens JWT. As operações administrativas exigem autorização compatível com o perfil de administrador.
4. O e-mail é normalizado para minúsculas e validado para evitar duplicidade de cadastro.
5. Um pedido deve conter pelo menos um produto ou um combo.
6. O endereço de entrega utiliza informações como CEP, logradouro, número, bairro, cidade e estado.
7. A área de entrega validada pelo serviço compreende Salvador e Lauro de Freitas.
8. O cálculo da entrega utiliza a distância da rota. As faixas configuradas são: até 5 km, R$ 4,00; acima de 5 km até 10 km, R$ 7,00; acima de 10 km, R$ 12,00.
9. A localização de origem configurada para o cálculo é Atacadão São Caetano, Salvador, Bahia.
10. Ao criar o pedido, o backend realiza novamente o cálculo da entrega e valida a localização do endereço informado.
11. O pedido é registrado inicialmente com status `Pendente`.
12. As formas de pagamento disponíveis no código são Pix, Dinheiro, cartão de crédito e cartão de débito. A aplicação registra a forma selecionada, mas não realiza processamento financeiro por meio de um gateway.
13. Um combo deve possuir ao menos um item, quantidades positivas e categorias válidas, sem repetição. A configuração utiliza preço fixo ou desconto positivo, conforme as validações do backend.
14. As imagens de produtos e combos aceitam os formatos JPEG, PNG e WEBP, com limite de 5 MB.
15. Na atualização de produtos ou combos, a imagem existente é preservada quando não é enviada uma nova imagem.
16. O fluxo de recuperação de senha utiliza token de uso único, com validade de 30 minutos e armazenamento do hash do token.
17. A alteração de senha pelo perfil exige a senha atual quando uma nova senha é informada.
18. As fotos de perfil são selecionadas a partir de identificadores predefinidos pela aplicação; não há envio livre de imagem de perfil nesse fluxo.

## 6. Integrações externas

### 6.1 ViaCEP

O frontend consulta o serviço ViaCEP para obter informações de endereço a partir do CEP informado no carrinho.

### 6.2 OpenStreetMap Nominatim

O backend utiliza o Nominatim para converter o endereço em coordenadas geográficas e auxiliar na identificação da localidade. A validação de entrega contempla Salvador e Lauro de Freitas.

### 6.3 OSRM

O backend consulta o serviço OSRM para obter a distância de uma rota rodoviária entre a origem configurada e o endereço de entrega. O resultado é utilizado no cálculo da taxa de entrega.

### 6.4 Brevo

A integração com a API Brevo é utilizada para o envio de mensagens de recuperação de senha. A chave de acesso é obtida pela variável de ambiente `BREVO_API_KEY`.

### 6.5 Supabase Storage

O Supabase Storage armazena imagens de produtos e combos no bucket `cone-nobre-imagens`, organizadas nas pastas `lanches/` e `combos/`. O backend valida os formatos JPEG, PNG e WEBP e o limite de tamanho de 5 MB. A configuração utiliza `SUPABASE_URL` e `SUPABASE_SECRET_KEY`.

### 6.6 Pagamentos

A versão documentada não possui integração com gateway de pagamento. A forma de pagamento escolhida é registrada no pedido, sem cobrança eletrônica, processamento de cartão ou geração de QR Code Pix pela aplicação.

## 7. Endpoints da API

As URLs locais configuradas para desenvolvimento são:

- `https://localhost:7068`
- `http://localhost:5221`

A URL-base utilizada pelos serviços Angular é `https://cone-nobre-api.onrender.com/api`.

| Método | Endpoint | Acesso | Descrição |
|---|---|---|---|
| POST | `/api/Auth/registrar` | Público | Cadastro de cliente. |
| POST | `/api/Auth/login` | Público | Autenticação e emissão de JWT. |
| POST | `/api/Auth/registrar-admin` | Chave de configuração | Registro inicial de administrador por meio do cabeçalho `X-Admin-Setup-Key`. |
| POST | `/api/Auth/solicitar-recuperacao` | Público | Solicitação de recuperação de senha. |
| POST | `/api/Auth/redefinir-senha` | Público | Redefinição de senha utilizando token. |
| GET | `/api/Lanches` | Público | Listagem de produtos. |
| POST | `/api/Lanches` | Administrador | Cadastro de produto. |
| PUT | `/api/Lanches/{id}` | Administrador | Atualização de produto. |
| DELETE | `/api/Lanches/{id}` | Administrador | Exclusão de produto. |
| GET | `/api/Combos` | Público | Listagem de combos. |
| GET | `/api/Combos/{id}` | Público | Consulta de combo por identificador. |
| POST | `/api/Combos` | Administrador | Cadastro de combo. |
| PUT | `/api/Combos/{id}` | Administrador | Atualização de combo. |
| DELETE | `/api/Combos/{id}` | Administrador | Exclusão de combo. |
| GET | `/api/ItemPedido` | Público | Listagem de itens de pedido. |
| POST | `/api/ItemPedido` | Autenticado | Cadastro de item de pedido. |
| GET | `/api/Pedido` | Cliente/Administrador | Consulta de pedidos conforme o perfil autenticado. |
| POST | `/api/Pedido/calcular-entrega` | Cliente/Administrador | Cálculo de distância e taxa de entrega. |
| POST | `/api/Pedido` | Cliente/Administrador | Criação de pedido. |
| PUT | `/api/Pedido/{id}/status` | Administrador | Atualização do status do pedido. |
| DELETE | `/api/Pedido/{id}` | Administrador | Exclusão de pedido, conforme regras do serviço. |
| GET | `/api/Usuario/meu-perfil` | Autenticado | Consulta do próprio perfil. |
| PUT | `/api/Usuario/meu-perfil` | Autenticado | Atualização do próprio perfil. |
| PUT | `/api/Usuario/minha-foto` | Autenticado | Atualização da foto de perfil selecionada. |
| GET | `/api/Usuario` | Administrador | Listagem de usuários. |
| POST | `/api/Usuario` | Administrador | Cadastro de cliente pela área administrativa. |
| POST | `/api/Usuario/cadastrar-admin` | Administrador | Cadastro de administrador. |
| PUT | `/api/Usuario/{id}` | Administrador | Atualização de usuário. |
| DELETE | `/api/Usuario/{id}` | Administrador | Remoção ou desativação de usuário conforme regras do serviço. |

Os endpoints de produtos e combos recebem dados em `multipart/form-data` quando há envio de imagem. Os demais endpoints utilizam os formatos definidos nos respectivos controllers, incluindo JSON.

## 8. Configuração e execução

### 8.1 Pré-requisitos

- .NET SDK 10;
- Node.js compatível com Angular 19;
- npm;
- instância PostgreSQL local ou serviço PostgreSQL acessível;
- credenciais dos serviços externos utilizados na execução.

### 8.2 Configuração do backend

Configure a conexão com o banco de dados, os parâmetros de JWT e as credenciais das integrações por variáveis de ambiente ou User Secrets. As seguintes configurações são utilizadas pelo projeto:

| Variável | Finalidade |
|---|---|
| `ConnectionStrings__Bancodedados` | String de conexão PostgreSQL. |
| `Jwt__Key` | Chave de assinatura dos tokens JWT. |
| `Jwt__Issuer` | Emissor do token JWT. |
| `Jwt__Audience` | Audiência do token JWT. |
| `AdminSetup__Key` | Chave de configuração para registro inicial de administrador. |
| `BREVO_API_KEY` | Credencial da API Brevo. |
| `SUPABASE_URL` | URL do projeto Supabase. |
| `SUPABASE_SECRET_KEY` | Credencial de acesso ao Supabase Storage. |

Execução local:

```bash
cd DesafioSprint03_Web
dotnet restore
dotnet run
```

Para aplicar as migrations ao banco configurado, quando necessário:

```bash
dotnet ef database update
```

O comando requer a ferramenta `dotnet-ef` compatível com a versão do projeto. A documentação interativa dos endpoints é disponibilizada pelo Swagger no endereço `/swagger` da aplicação em execução.

### 8.3 Configuração do frontend

```bash
cd LanchonetSprint
npm install
npm start
```

Por padrão, o servidor de desenvolvimento Angular fica disponível em `http://localhost:4200`.

Os serviços Angular utilizam a URL-base da API configurada no código-fonte. Para executar frontend e backend localmente em conjunto, a URL-base deve apontar para o endereço local da API. A origem do frontend também deve estar autorizada na configuração CORS do backend.

### 8.4 Build do frontend

```bash
npm run build
```

A configuração de build do projeto define a saída em `dist/lanchonet-sprint`.

## 9. Segurança

- Credenciais, chaves privadas, strings de conexão e tokens não devem ser armazenados no repositório.
- A chave secreta do Supabase deve permanecer exclusivamente no ambiente do backend.
- A aplicação deve ser publicada utilizando HTTPS.
- A chave `AdminSetup__Key` deve ser protegida e não deve ser disponibilizada no código público do frontend.
- As origens autorizadas devem ser configuradas de acordo com os endereços efetivos do frontend.
- A disponibilidade dos serviços externos de CEP, geocodificação, roteamento, e-mail e armazenamento depende dos respectivos provedores.

## 10. Limitações técnicas

- O sistema registra a forma de pagamento selecionada, mas não processa pagamentos eletrônicos.
- O cálculo de entrega depende dos serviços externos ViaCEP, Nominatim e OSRM.
- O envio de e-mails de recuperação depende da configuração válida da credencial Brevo.
- O armazenamento de imagens depende da configuração do Supabase Storage.
- A URL-base da API utilizada pelo frontend está definida nos serviços Angular, devendo ser ajustada para ambientes diferentes quando necessário.

## 11. Publicação

A solução está organizada em dois projetos independentes: `LanchonetSprint` (frontend) e `DesafioSprint03_Web` (backend). O frontend é destinado à publicação em hospedagem compatível com aplicações web estáticas, enquanto o backend requer ambiente de execução ASP.NET Core e acesso ao banco PostgreSQL.

A URL de API configurada nos serviços Angular é `https://cone-nobre-api.onrender.com`.
