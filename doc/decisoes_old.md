# Mantisse — decisões do projeto

## Produto e desenvolvimento

O Mantisse é uma aplicação web para apoiar o aprendizado de vendas complexas, considerando o produto, a metodologia e o objetivo da simulação. O propósito é desenvolver o vendedor, sem punição ou competição.

A stack escolhida é ASP.NET Core com C#, PostgreSQL, Python e Angular. A interface web será adaptável a telas de desktop e dispositivos móveis. Recursos PWA, como instalação pela tela inicial, são uma camada adicional. Aplicativo mobile nativo fica para depois.

O desenvolvimento seguirá orientação DDD. Ari conduz a execução e prefere apoio didático, passo a passo. O MVP será profissional e destinado à produção; a abordagem didática não implica atalhos de qualidade ou segurança.

### Diretrizes didáticas e arquiteturais

O desenvolvimento do serviço de identidade tem também uma finalidade didática. Cada decisão de projeto deve ser registrada neste documento, com sua justificativa e os efeitos relevantes para a arquitetura. O código deve conter comentários que expliquem o propósito e o funcionamento dos elementos cuja compreensão não seja evidente. Os comentários complementam a documentação das decisões; não a substituem.

A implementação deve respeitar os princípios de Robert C. Martin (Uncle Bob), incluindo SOLID, separação de responsabilidades e a regra de dependências associada à Clean Architecture. A aplicação desses princípios deve ser explicada nas decisões pertinentes, sem introduzir abstrações ou padrões sem uma necessidade concreta.

As abstrações serão introduzidas quando houver uma necessidade identificável. Interfaces separam camadas ou implementações quando um contrato é útil; classes abstratas compartilham comportamento comum real; factories encapsulam criação quando as regras de construção justificam isso. Não será criada uma interface para cada classe por convenção. `sealed` só será usado quando houver razão para proibir herança.

Agentes de IA fazem parte da visão do produto. Onde serão hospedados e como serão orquestrados ainda não foi definido. A preferência é desenvolver e operar serviços próprios sempre que viável, evitando dependências desnecessárias de terceiros. Componentes e bibliotecas consolidados do ecossistema .NET podem ser usados para mecanismos críticos de segurança.

## Serviço de identidade e acesso

O serviço gerenciará identidades e perfis, autenticará as pessoas e emitirá tokens de acesso. As chamadas protegidas usarão tokens de acesso no formato JWT. Cada API validará os tokens recebidos e autorizará suas próprias operações.

Inicialmente, o serviço ficará no repositório `morato-labs/mantisse`, com responsabilidades próprias. Extraí-lo para outro repositório ou implantá-lo de forma independente poderá ser avaliado depois. A decisão sobre repositório não define a topologia de implantação.

### Desenvolvimento local e paridade com produção

O serviço de identidade será desenvolvido e testado localmente como o serviço real que o Mantisse consumirá, não como um protótipo descartável. A solução local deverá usar os mesmos fluxos e componentes previstos para produção, incluindo autenticação, emissão e validação de tokens e proteção das APIs.

As diferenças entre os ambientes serão tratadas por configuração, como endereços, credenciais e chaves ou certificados. O desenvolvimento não usará autenticação simulada nem atalhos que alterem o fluxo de segurança previsto para produção. A hospedagem e a topologia de implantação continuam em aberto.

Cada identidade terá um perfil. Um perfil poderá estar associado a várias identidades. Cada perfil reunirá permissões que autorizam ações. No backend ASP.NET Core, endpoints e ações serão protegidos por autorização, usando `[Authorize]` e políticas de permissão quando apropriado. A API será responsável por autorizar suas operações. Como a interface refletirá as permissões fica para uma etapa posterior.

## Fluxo web com BFF

O Mantisse usará um BFF (Backend for Frontend) em ASP.NET Core/C# entre a aplicação Angular e as APIs. O BFF é um serviço compartilhado da aplicação, ativo para atender vários usuários; não haverá uma instância do BFF por pessoa. Cada usuário autenticado terá sua própria sessão no BFF.

No login, o serviço de identidade valida as credenciais da pessoa. O BFF estabelece a sessão da aplicação web e mantém no servidor os tokens de acesso que usa para chamar as APIs. O navegador conversa com o BFF por meio de um cookie de sessão protegido. O token de acesso não será exposto diretamente ao JavaScript do Angular nesse fluxo.

As comunicações usarão HTTPS. Não haverá API Gateway no recorte atual. Mensageria não fará parte do fluxo síncrono de autenticação; seu uso em outros processos será avaliado caso a caso.

## Sessões e logout

Usaremos os nomes **Sessão do BFF** e **Sessão de Identidade**. A Sessão de Identidade representa a autenticação da pessoa no serviço de identidade. Sozinha, não concede acesso às APIs. O BFF usa tokens de acesso para chamar as APIs em nome do usuário.

Fechar ou deixar a aplicação web não equivale a fazer logout. Sem logout, a sessão pode continuar válida conforme suas regras de expiração. No logout, o BFF encerra a sessão específica daquele usuário e solicita ao serviço de identidade o encerramento da Sessão de Identidade correspondente. O serviço BFF e as sessões de outros usuários permanecem ativos.

As sessões terão expiração por inatividade. A atividade será uma ação do usuário que provoque mudança de tela; uma tela sem atividade além do limite configurado expirará a sessão. O prazo será configurado e aplicado no servidor pelo BFF. Atualizações automáticas em segundo plano não contarão como atividade. O prazo exato e se a expiração por inatividade do BFF também encerrará a Sessão de Identidade ainda não foram definidos.

O BFF deverá permanecer disponível em produção. Disponibilidade do serviço e validade das sessões individuais são assuntos distintos.

## Direção em discussão para o MVP

A jornada considerada é empresarial: o gestor compra e configura uma avaliação, envia-a aos profissionais e recebe análise do processo comercial, do produto e das oportunidades observadas. O vendedor recebe um relatório próprio, com pontos fortes e plano de melhoria; algumas observações podem ser exclusivas do gestor.

Está proposta uma revisão gratuita para cada profissional avaliado. Na modalidade individual, o vendedor agenda a revisão. No plano empresarial, o gestor define o envio, com pelo menos uma semana para o profissional praticar o plano de melhoria. A avaliação deve ser formativa, sem punição ou competição.

Essa direção ainda não fecha o recorte final do MVP nem os critérios de avaliação.

## Perfis comerciais, backoffice e acesso às APIs

Os perfis comerciais são padrões definidos pelo sistema. O administrador comercial (gerente) não pode alterar os perfis nem suas permissões. Esses perfis controlam somente o acesso às funcionalidades e aos recursos do Mantisse; não concedem acesso à infraestrutura, ao banco de dados diretamente ou aos arquivos de código.

O backoffice do Mantisse será acessível somente ao proprietário do produto. O acesso operacional à infraestrutura, aos bancos de dados e ao código permanece separado e é gerenciado fora dos perfis comerciais do Mantisse.

Toda chamada a uma operação protegida deverá apresentar um token de acesso válido. A API validará o token e autorizará a operação considerando a identidade representada — pessoa ou serviço — e as permissões aplicáveis. Sem token válido ou sem a permissão necessária, o acesso será negado.

No fluxo web, o BFF usará OpenID Connect Authorization Code com PKCE. O token de acesso apresentado à API identificará o usuário autenticado e o cliente BFF. O BFF manterá os tokens no servidor; o navegador receberá somente um cookie seguro de sessão. O `client_secret`, quando usado na configuração do cliente, permanecerá protegido no servidor e nunca será exposto ao navegador.

O token obtido somente por Client Credentials identifica o BFF ou serviço chamador, não um usuário. Esse fluxo fica reservado a chamadas entre serviços sem uma pessoa agindo em nome próprio. A API validará o token recebido antes de autorizar cada operação.

## Decisões de persistência e EF Core

### Escolha de EF Core e PostgreSQL

O serviço usará a integração EF Core do OpenIddict com o provider Npgsql para PostgreSQL. Essa escolha usa o banco já definido para o Mantisse e o mecanismo de persistência oficialmente suportado pelo OpenIddict.

Os pacotes instalados incluem `OpenIddict.EntityFrameworkCore` 7.10.1 e `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.4 na Infrastructure. O projeto também usa EF Core 10.0.16. O OpenIddict fornece as entidades e stores para seus próprios registros de protocolo. Esses componentes não autenticam usuários Mantisse nem substituem o modelo de identidades, credenciais ou permissões de negócio.

### Papel do `IdentityDbContext`

`IdentityDbContext` deriva de `DbContext`, a unidade de trabalho do EF Core que mantém o modelo e executa operações de persistência. Seu construtor recebe `DbContextOptions<IdentityDbContext>` e repassa esse objeto ao construtor-base com `base(options)`.

`DbContextOptions<TContext>` associa configurações a um tipo específico de contexto. Para este caso, `IdentityDbContext` dentro dos sinais `< >` informa ao EF Core quais opções pertencem a esse contexto. As opções incluem o provider PostgreSQL e a configuração da conexão. O contêiner de dependências fornece essas opções quando cria o contexto.

O contexto é uma classe concreta e não possui interface, classe abstrata ou factory própria. Essa decisão evita abstrações sem necessidade atual. O EF Core consegue criar e gerenciar o contexto por `AddDbContext`.

### Modelo OpenIddict e stores

A configuração `options.UseOpenIddict()` é aplicada ao `DbContextOptionsBuilder` durante o registro do contexto. Ela inclui no modelo EF Core as entidades padrão que o OpenIddict precisa persistir.

O registro `AddOpenIddict().AddCore(...UseEntityFrameworkCore().UseDbContext<IdentityDbContext>())` configura os stores do OpenIddict. Esses stores são os componentes de armazenamento que consultam e gravam aplicações clientes, autorizações, escopos e tokens usando o contexto indicado.

São duas configurações complementares: `UseOpenIddict()` inclui as entidades no modelo do EF Core; `UseEntityFrameworkCore().UseDbContext<IdentityDbContext>()` informa ao OpenIddict qual implementação de stores usar e qual contexto esses stores devem acessar.

A palavra “autorização” pode se referir a objetos diferentes. As autorizações OAuth/OIDC armazenadas pelo OpenIddict pertencem ao protocolo. As permissões de negócio que determinam o que um perfil comercial pode fazer pertencem ao Mantisse e não são criadas por essa integração.

### Registro por camadas e Bootstrap

A API é o ponto de entrada executável. O `Program` cria o builder e chama o método do Bootstrap. O Bootstrap coordena a composição da aplicação e delega à Infrastructure o registro de suas tecnologias. A Infrastructure conhece os detalhes do EF Core, Npgsql e persistência OpenIddict.

O método `AddIdentityInfrastructure` é uma extensão pública e estática de `IServiceCollection`. `IServiceCollection` é uma interface que descreve a coleção de serviços do contêiner. O objeto concreto é criado pelo builder do ASP.NET Core; o método recebe e devolve essa mesma coleção, acrescentando os registros necessários. A palavra `this` no primeiro parâmetro permite a chamada `services.AddIdentityInfrastructure(...)` e não faz o método chamar a si mesmo.

`AddDbContext<IdentityDbContext>` registra a forma de criar o contexto. O contêiner o cria quando solicitado; esse registro, por si só, não abre uma conexão nem cria tabelas. `UseNpgsql(connectionString)` configura o provider e a conexão. A connection string vem de configuração, não fica escrita no código.

A classe `DependencyInjection` do Bootstrap é distinta da classe homônima da Infrastructure. A primeira coordena os registros e chama a segunda. O fluxo é `Program → Bootstrap → Infrastructure`.

### Segredos e banco local

O PostgreSQL local usado no desenvolvimento é a versão 18 e escuta na porta `5432`. Foi criado o banco `mantisse_identity` e a role de aplicação `mantisse_identity_app`. A senha e a connection string são mantidas em User Secrets, fora do código versionado. A API iniciou com a configuração e executou a migração contra esse banco.

O listener local foi observado em `0.0.0.0` e `::`, ou seja, vinculado a todas as interfaces. A exposição pela rede depende também do firewall. A configuração de acesso de rede deverá ser revista para limitar conexões às necessárias.

## Migrações do EF Core

### Localização e ferramentas

As migrações ficam inicialmente em `Mantisse.Identity.Infrastructure`, junto ao `IdentityDbContext` e ao provider. Isso mantém o esquema versionado próximo do modelo que o define e evita criar um projeto adicional sem necessidade atual. A separação em um projeto de migrações poderá ser revista se a implantação ou o ciclo de vida exigir outro assembly.

As migrações são geradas por ferramentas do EF Core, não por um assistente visual padrão do Visual Studio. No Visual Studio, o comando `Add-Migration` é executado pela Package Manager Console. Também é possível usar `dotnet ef` pela linha de comando. Ambos geram arquivos de código no projeto-alvo.

`Microsoft.EntityFrameworkCore.Tools` 10.0.16 foi instalado na Infrastructure para habilitar os comandos PMC. `Microsoft.EntityFrameworkCore.Design` 10.0.16 está referenciado na Infrastructure e na API. A referência na API foi necessária porque ela é o projeto de inicialização usado pelas ferramentas; o pacote Tools instalado apenas no projeto-alvo não atendia esse requisito.

### Projeto-alvo e projeto de inicialização

Nas ferramentas EF Core, o **projeto-alvo** recebe os arquivos gerados. O **projeto de inicialização** é compilado e executado em tempo de design para carregar configuração, modelo e serviços.

Neste serviço, a Infrastructure é o projeto-alvo porque contém o contexto e as migrações. A API é o projeto de inicialização porque chama o Bootstrap, que registra a Infrastructure. O ambiente `Development` permite à API carregar a configuração local, incluindo User Secrets.

A migração foi gerada com:

```powershell
Add-Migration InitialOpenIddictSchema -Project Mantisse.Identity.Infrastructure -StartupProject Mantisse.Identity.Api -Context IdentityDbContext -OutputDir Persistence\Migrations -Args '--environment Development'
```

### O que `Add-Migration` faz

`Add-Migration` compara o modelo EF Core atual com o snapshot da última migração. Ele gera uma classe de migração com `Up` e `Down`, além de atualizar o snapshot do modelo.

`Up` descreve como levar o banco ao novo estado. `Down` descreve como reverter essa migração. `Down` não é executado automaticamente depois de `Up`; as ferramentas o usam quando se solicita uma volta a uma migração anterior. Se a reversão remover tabelas que já contêm dados, esses dados podem ser perdidos.

Gerar uma migração não conecta ao banco nem modifica suas tabelas. Se uma migração ainda não foi aplicada, `Remove-Migration` remove a migração mais recente e atualiza o snapshot sem alterar o banco.

### O que `Update-Database` faz

`Update-Database` conecta ao banco indicado pela configuração do contexto e compara as migrações existentes com os registros em `__EFMigrationsHistory`. Essa tabela guarda os identificadores das migrações já aplicadas e a versão do EF Core.

O EF Core aplica, em ordem, as migrações pendentes, executando o método `Up` de cada uma. Ao concluir cada migração, registra seu identificador no histórico. Se for solicitado um destino anterior, executa `Down` nas migrações que precisam ser revertidas.

A primeira execução tentou consultar `__EFMigrationsHistory` antes de essa tabela existir. O PostgreSQL retornou erro para essa consulta inicial. Em seguida, o EF Core criou a tabela de histórico, bloqueou sua aplicação para evitar concorrência, aplicou a migração e gravou o registro. A saída terminou em `Done.`, confirmando a conclusão.

A chamada usada para o banco local foi:

```powershell
Update-Database -Project Mantisse.Identity.Infrastructure -StartupProject Mantisse.Identity.Api -Context IdentityDbContext -Args '--environment Development'
```

Essa operação altera o esquema do banco. Por isso, as migrações são revisadas antes de aplicadas. Para produção, a forma de implantação ainda será definida; o EF Core pode gerar um script SQL revisável com `Script-Migration`, em vez de aplicar migrações diretamente pela aplicação.

### Migração inicial aplicada

A migração `20261217224346_InitialOpenIddictSchema` foi aplicada ao banco local. Seu `Up` criou as tabelas `OpenIddictApplications`, `OpenIddictScopes`, `OpenIddictAuthorizations` e `OpenIddictTokens`, com chaves estrangeiras e índices. O banco também contém a tabela de histórico `__EFMigrationsHistory`.

O `Down` da migração remove as quatro tabelas do OpenIddict. A migração inicial não cria tabelas de usuários, credenciais ou permissões de negócio do Mantisse. Os stores do OpenIddict não implementam autenticação de pessoas.

Um “schema” de EF Core/migração descreve as mudanças estruturais do banco. No PostgreSQL, schema também designa um namespace dentro do banco. Esta migração criou as tabelas no schema PostgreSQL padrão; ela não criou um schema separado.

## Em aberto

- Recorte final do MVP Mantisse e critérios observáveis para avaliar a competência comercial.
- Fluxos de cadastro e login, armazenamento de credenciais e regras de autorização detalhadas.
- Validade, renovação e revogação de tokens; duração exata das sessões e regras completas de encerramento.
- Armazenamento de sessões no BFF e sua proteção no servidor.
- Confirmação de conta, recuperação de senha e solução confiável de envio de e-mail antes do lançamento, caso esses fluxos sejam oferecidos.
- Integração entre aplicações e topologia de implantação do serviço de identidade.
- Necessidade futura de gateway e uso de mensageria fora do fluxo síncrono de autenticação.
- Hospedagem e orquestração dos componentes de IA.
- Mecanismo de autenticação de credenciais e integração dessas credenciais com as identidades do Mantisse.
- Persistência das identidades e credenciais, incluindo seu modelo e sua integração com os registros do OpenIddict.
- Configuração detalhada da conexão PostgreSQL e processo operacional de migrações em produção.
- Formato e configuração de assinatura, criptografia, validade, renovação e revogação dos tokens, respeitando a decisão de usar tokens de acesso JWT.
- Mecanismo pelo qual as APIs obterão chaves e validarão os tokens.
- Revisão da exposição de rede do PostgreSQL local, que escuta em todas as interfaces.
- Nova auditoria de vulnerabilidades da solução após a instalação de `Microsoft.EntityFrameworkCore.Design` na API.

## Estado da implementação do serviço de identidade

A solução `Mantisse.slnx` está organizada em `src` e contém `Mantisse.Identity.Api`, `Mantisse.Identity.Application`, `Mantisse.Identity.Bootstrap`, `Mantisse.Identity.Domain` e `Mantisse.Identity.Infrastructure`. O projeto `Mantisse.Identity.Domain.Tests` também está em `src`.

A API é uma Web API ASP.NET Core em `net10.0`, sem autenticação pré-configurada e com OpenAPI habilitado. O endpoint `/openapi/v1.json` respondeu corretamente. A solução compila com a composição atual de API, Bootstrap e Infrastructure.

No domínio, `UserIdentity` representa uma identidade com identificador interno e estado ativo/inativo. A criação, desativação e reativação têm testes aprovados. Login, credenciais, emissão e validação de tokens ainda não foram implementados.

Ari conduz a execução e as alterações pelo Visual Studio, com orientação didática e passo a passo. As mudanças são feitas uma etapa por vez.

## Servidor OpenID Connect

O serviço de identidade usará OpenIddict como servidor OpenID Connect, tanto no desenvolvimento local quanto em produção. A integração da autenticação das credenciais, da persistência e da validação dos tokens nas APIs será feita gradualmente, preservando os fluxos previstos para produção.

O pacote `OpenIddict.Server.AspNetCore` 7.10.1 está instalado no Bootstrap. O pacote `OpenIddict.EntityFrameworkCore` 7.10.1 e o provider Npgsql 10.0.4 estão instalados na Infrastructure. A configuração atual persiste os registros do OpenIddict; os endpoints do servidor OIDC, os clientes, as credenciais das pessoas e a emissão de tokens ainda não foram implementados.

## Próxima etapa de desenvolvimento

Conferir no PostgreSQL local a presença das quatro tabelas OpenIddict e o registro de `20261217224346_InitialOpenIddictSchema` em `__EFMigrationsHistory`. Em seguida, rodar nova auditoria de vulnerabilidades da solução após a referência de EF Design na API. Depois, avançar para configurar e verificar os componentes do servidor OpenID Connect, explicando cada decisão antes da implementação.
