# Mantisse — decisões do projeto

**Consolidado em 22/12/2026.** Este documento reúne decisões do produto Mantisse e do serviço compartilhado de identidade, autenticação e autorização. Itens marcados como pendentes ou em aberto ainda não foram aprovados.

## 1. Produto e desenvolvimento

O Mantisse é uma aplicação SaaS web de simulação de vendas complexas com IA. A avaliação considera o contexto do produto, a metodologia de vendas e o objetivo da simulação. O propósito é orientar aprendizado e desenvolvimento, não apenas treinar respostas a objeções nem rotular ou punir vendedores.

A stack escolhida é ASP.NET Core com C#, PostgreSQL, Python e Angular. A interface web será adaptável a telas de desktop e dispositivos móveis. Recursos PWA podem ser considerados como camada adicional. Aplicativo mobile nativo fica para depois.

O desenvolvimento seguirá orientação DDD. Ari conduz as mudanças localmente pelo Visual Studio e prefere apoio didático, curto e passo a passo. O MVP deverá ser profissional e adequado à produção; a finalidade didática não justifica atalhos de qualidade ou segurança.

### Diretrizes didáticas e arquiteturais

Cada decisão de projeto deve ser explicada neste documento e acompanhada de comentários pertinentes no código. Os comentários devem esclarecer propósito ou funcionamento quando isso não for evidente. Eles complementam o registro de decisões.

A implementação deve respeitar os princípios de Robert C. Martin (Uncle Bob), incluindo SOLID, separação de responsabilidades e a regra de dependências da Clean Architecture. Interfaces, classes abstratas, factories e outras abstrações só serão introduzidas quando houver uma necessidade concreta. Não será criada uma interface para cada classe por convenção. `sealed` será usado apenas quando houver motivo para impedir herança.

Agentes de IA fazem parte da visão do produto. Hospedagem e orquestração ainda não foram definidas. A preferência é desenvolver e operar serviços próprios quando viável, evitando dependências desnecessárias de terceiros. Bibliotecas consolidadas do ecossistema .NET podem ser usadas para mecanismos críticos de segurança.

## 2. Serviço compartilhado de identidade e acesso

O serviço de identidade e acesso será uma infraestrutura reutilizável por Mantisse e por outras plataformas SaaS. Ele será responsável por autenticar contas centrais e emitir tokens conforme os fluxos configurados. Cada API de produto continuará responsável por validar os tokens recebidos e autorizar suas próprias operações e recursos.

O serviço está inicialmente no repositório `morato-labs/mantisse`, com responsabilidades próprias. Separá-lo em outro repositório ou implantá-lo de forma independente poderá ser avaliado depois. A localização no repositório não define a topologia de implantação.

O desenvolvimento local deverá usar os mesmos fluxos e componentes previstos para produção. Diferenças entre ambientes serão tratadas por configuração, como endereços, credenciais e certificados. Não serão usados fluxos simulados que mudem o comportamento de segurança previsto para produção. Hospedagem e topologia de implantação continuam em aberto.

### Conta central e privilégios por produto e conta empresarial

A conta de identidade é compartilhada entre as aplicações. O e-mail será o identificador único de login no serviço central. A mesma pessoa poderá usar a mesma conta e credenciais no Mantisse, no CRM Mantisse e em outras plataformas conectadas.

A identidade da pessoa não concede, por si só, os mesmos privilégios em todos os produtos. Os privilégios serão específicos da aplicação e do contexto empresarial correspondente. Uma pessoa que use Mantisse e CRM poderá ter perfis diferentes em cada produto.

O identificador da pessoa será global no serviço de identidade. O CNPJ identifica a empresa na relação comercial; não substitui o identificador individual do usuário. O modelo de dados e a forma exata de representar esse contexto nos tokens ainda não foram definidos.

Há três figuras administrativas distintas:

- **Administrador Geral das Plataformas SaaS:** Ari, como proprietário, terá um backoffice central com acesso administrativo transversal aos usuários e sistemas comercializados.
- **Administrador da conta do cliente:** quando uma assinatura de produto é confirmada para uma empresa identificada pelo CNPJ, o usuário comprador será liberado como administrador daquela conta naquele produto.
- **Usuários do produto:** o administrador da conta poderá cadastrar usuários, como vendedores no Mantisse, e atribuir perfis disponibilizados pelo próprio produto.

O Administrador Geral não é o mesmo papel que o administrador da conta do cliente. O acesso operacional a infraestrutura, bancos de dados e código permanece separado dos perfis comerciais e é gerenciado fora deles.

Os perfis comerciais serão definidos pelo sistema. O administrador da conta poderá atribuir os perfis permitidos, mas não alterar suas definições ou permissões. Esses perfis concedem acesso apenas a recursos do respectivo produto.

### Assinaturas e liberação de acesso

O fluxo de negócio definido é: após confirmação positiva da assinatura de um produto, o sistema de pagamento notificará o sistema de acesso. A liberação será vinculada à empresa/CNPJ, ao produto e ao usuário que administrará a conta contratada. A ativação da assinatura libera o acesso empresarial ao produto e o papel de administrador daquela conta; não cria privilégios globais para esse usuário.

A integração técnica ainda não foi implementada. Validação e autenticidade dos eventos, idempotência, tratamento de repetição, cancelamento, inadimplência, renovação e suspensão de acesso ainda precisam ser especificados. O cadastro de vendedores e a atribuição dos perfis do produto também não foram implementados.

OpenIddict mantém registros de clientes OAuth/OIDC, como BFFs. Esses clientes de protocolo não representam empresas, CNPJs nem assinaturas SaaS.

### Autorização nas aplicações

Toda chamada a uma operação protegida deverá apresentar um access token válido. A API do recurso validará o token e autorizará a operação conforme a identidade e as permissões aplicáveis ao produto e à conta. Sem token válido ou sem a permissão necessária, o acesso será negado.

A autorização não será considerada concluída apenas porque o login central foi bem-sucedido. A autorização efetiva de cada ação será aplicada pela API responsável pelo recurso. Como os perfis, permissões, vínculos com empresas e respectivas declarações serão persistidos e representados nos tokens ainda será definido.

## 3. Fluxo web com BFF e sessões

No Mantisse, o fluxo web usará um BFF (Backend for Frontend) em ASP.NET Core/C# entre a aplicação Angular e as APIs. O BFF é um serviço da aplicação que atende vários usuários; não haverá uma instância por pessoa. Cada usuário autenticado terá sua própria sessão no BFF.

No login, o serviço central de identidade autentica a pessoa. O BFF mantém os tokens no servidor e chama as APIs em nome do usuário. O navegador conversa com o BFF usando um cookie de sessão protegido. Nesse fluxo, o token de acesso não será exposto ao JavaScript do Angular.

O fluxo aprovado para login web é OpenID Connect Authorization Code com PKCE. O BFF atua como cliente OIDC. O serviço compartilhado de identidade atua como servidor OIDC. As APIs são recursos protegidos. Se houver `client_secret`, ele permanecerá no servidor e nunca será exposto ao navegador.

Client Credentials fica reservado a chamadas entre serviços sem uma pessoa agindo em nome próprio. O token desse fluxo identifica o serviço cliente, não um usuário, e não deve ser usado para atribuir ações a uma pessoa.

As comunicações usarão HTTPS. Não haverá API Gateway no recorte atual. Mensageria não fará parte do fluxo síncrono de autenticação; seu uso em outros processos será avaliado caso a caso. A aplicação OIDC de cada outro produto e seu BFF ainda precisarão ser registrados e configurados.

Usaremos os nomes **Sessão do BFF** e **Sessão de Identidade**. A Sessão de Identidade representa a autenticação da pessoa no serviço central. Sozinha, não concede acesso às APIs. O BFF usa tokens para chamar as APIs.

Fechar ou deixar a aplicação web não equivale a fazer logout. No logout, o BFF encerra a sessão daquele usuário e solicita ao serviço de identidade o encerramento da Sessão de Identidade correspondente. Isso não encerra o serviço BFF nem as sessões de outros usuários.

As sessões terão expiração por inatividade. A atividade será uma ação do usuário que provoque mudança de tela; atualizações automáticas em segundo plano não contarão como atividade. O prazo será configurado e aplicado no servidor pelo BFF. O prazo exato e se a expiração da sessão do BFF também encerrará a Sessão de Identidade ainda não foram definidos.

O BFF deverá permanecer disponível em produção. Disponibilidade do serviço e validade das sessões individuais são assuntos distintos. Armazenamento, renovação e proteção das sessões no servidor ainda precisam ser especificados.

## 4. Direção de produto e escopo do MVP

A direção em discussão considera uma jornada empresarial: o gestor compra e configura uma avaliação, envia-a aos profissionais e recebe análise do processo comercial, do produto e das oportunidades observadas. O vendedor recebe um relatório próprio, com pontos fortes e plano de melhoria; algumas observações podem ser exclusivas do gestor.

Foi proposta uma revisão gratuita para cada profissional avaliado. Na modalidade individual, o vendedor agenda a revisão. No plano empresarial, o gestor define o envio, com pelo menos uma semana para o profissional praticar o plano de melhoria. A avaliação deve ser formativa, sem punição ou competição.

O público inicial, o recorte final do MVP, a jornada mínima e os critérios observáveis de avaliação permanecem em aberto. A direção empresarial ainda não constitui uma escolha final de público.

## 5. Persistência, ASP.NET Core Identity e OpenIddict

### PostgreSQL e EF Core

O serviço usa EF Core com o provider Npgsql para PostgreSQL. O banco local é PostgreSQL 18 e escuta na porta `5432`. Foram criados o banco `mantisse_identity` e a role de aplicação `mantisse_identity_app`. A connection string e a senha são mantidas em User Secrets, fora do código versionado.

O listener local foi observado em `0.0.0.0` e `::`, ou seja, vinculado a todas as interfaces. A exposição pela rede também depende do firewall. A configuração de acesso deverá ser revista para limitar conexões às necessárias.

Os pacotes principais informados são: OpenIddict 7.10.1, EF Core e ferramentas 10.0.16, ASP.NET Core Identity EF Core 10.0.16 e Npgsql EF provider 10.0.4. A auditoria de pacotes executada na solução não encontrou pacotes vulneráveis nos seis projetos.

### ASP.NET Core Identity sem páginas ASP.NET

ASP.NET Core Identity foi adotado como backend para contas e credenciais. Não serão criadas páginas ASP.NET: as interfaces do produto serão Angular. O Identity é usado como código e serviço de backend.

O contexto `IdentityDbContext` herda de `IdentityUserContext<IdentityUser<Guid>, Guid>`. Essa escolha persiste usuários e recursos de Identity sem incluir tabelas de roles do framework. O registro usa `AddIdentityCore<IdentityUser<Guid>>().AddEntityFrameworkStores<IdentityDbContext>()`.

A conta central é distinta dos vínculos e privilégios comerciais por produto e empresa. As roles padrão do ASP.NET Core Identity não foram usadas como modelo de autorização global. A ausência de `AspNetRoles` é intencional no esquema atual.

O e-mail como login único está decidido, mas a configuração e o esquema ainda não foram alterados para exigir e-mail não nulo e único. A migração atual permite `Email` e `NormalizedEmail` nulos e mantém índice não único em `NormalizedEmail`. A etapa planejada é configurar a unicidade no Identity e no banco, tornar os campos pertinentes obrigatórios e criar uma nova migração. A confirmação do e-mail não será obrigatória por esquema até que exista uma decisão deliberada sobre envio e confirmação de e-mail.

A aplicação ainda precisa implementar a busca/login por e-mail. A unicidade da coluna, isoladamente, não implementa o fluxo de autenticação.

O modelo de domínio `UserIdentity` (Guid e estado ativo/inativo) existe, mas ainda não está mapeado para a persistência ASP.NET Identity. A relação entre esse modelo de domínio e `IdentityUser<Guid>` deverá ser definida antes de implementar os casos de uso de conta.

### OpenIddict e servidor OIDC

OpenIddict é a escolha do projeto para implementar o servidor OpenID Connect, no desenvolvimento local e em produção. OpenIddict implementa o protocolo; a aplicação é responsável por autenticar as pessoas e fornecer a identidade autenticada ao pipeline.

A configuração `options.UseOpenIddict()` inclui as entidades necessárias ao modelo EF Core. `UseEntityFrameworkCore().UseDbContext<IdentityDbContext>()` configura os stores que persistem aplicações clientes, autorizações, escopos e tokens. São registros do protocolo. Eles não substituem contas, credenciais ou permissões comerciais.

O serviço foi executado localmente em `https://localhost:7238`. Os metadados em `/.well-known/openid-configuration` e as chaves em `/.well-known/jwks` foram verificados. A descoberta anuncia Authorization Code e Client Credentials. O servidor exige PKCE e anuncia somente o método `S256`. A chave de assinatura observada usa RS256.

Os endpoints `/connect/authorize` e `/connect/token` estão configurados com pass-through para a aplicação. Isso encaminha as solicitações aos handlers da aplicação, que ainda não foram implementados. Portanto, o servidor e seus metadados foram verificados, mas não existe ainda um login completo com emissão e validação de tokens por uma jornada real de usuário.

No ambiente Development, OpenIddict usa certificados locais de desenvolvimento para assinatura e criptografia. Fora desse ambiente, a configuração falha enquanto certificados próprios não forem configurados. Certificados de produção, armazenamento, rotação e operação permanecem pendentes. A documentação do OpenIddict recomenda separar certificados de assinatura e criptografia dos usados para HTTPS.

As APIs consumidoras ainda precisam ser configuradas para obter chaves e validar tokens. O uso de `[Authorize]` e políticas de autorização será definido conforme os casos de uso concretos.

Para detalhes do protocolo e da configuração, consulte a [documentação OpenIddict sobre criação de servidor](https://documentation.openiddict.com/guides/getting-started/creating-your-own-server-instance), a [integração ASP.NET Core](https://documentation.openiddict.com/integrations/aspnet-core) e as [credenciais de assinatura e criptografia](https://documentation.openiddict.com/configuration/encryption-and-signing-credentials).

## 6. Camadas e composição da aplicação

A API é o ponto de entrada executável. O `Program` cria o builder e chama o método do Bootstrap. O Bootstrap coordena a composição da aplicação e delega à Infrastructure o registro de tecnologias. A Infrastructure conhece EF Core, Npgsql e a persistência OpenIddict/Identity.

O método `AddIdentityInfrastructure` é uma extensão pública e estática de `IServiceCollection`. `IServiceCollection` é uma interface que descreve a coleção de serviços do contêiner. O objeto concreto é criado pelo builder do ASP.NET Core. O método recebe e devolve essa coleção para acrescentar registros. A palavra `this` no primeiro parâmetro permite a chamada `services.AddIdentityInfrastructure(...)`; ela não faz o método chamar a si mesmo.

`AddDbContext<IdentityDbContext>` registra como o contêiner cria o contexto. Esse registro, sozinho, não abre uma conexão nem cria tabelas. `UseNpgsql(connectionString)` configura provider e conexão. A classe `DependencyInjection` do Bootstrap é distinta da classe homônima da Infrastructure. O fluxo é `Program → Bootstrap → Infrastructure`.

O contexto não possui interface, classe abstrata ou factory própria. Não há necessidade atual para essas abstrações. O EF Core cria e gerencia o contexto por meio de `AddDbContext`.

## 7. Migrações do EF Core

### Localização e ferramentas

As migrações ficam em `Mantisse.Identity.Infrastructure`, junto ao contexto e ao provider. Isso mantém o esquema versionado próximo do modelo que o define e evita um projeto adicional sem necessidade atual. Um projeto separado de migrações poderá ser avaliado se implantação ou ciclo de vida exigirem outro assembly.

As migrações são geradas por ferramentas do EF Core, não por um assistente visual padrão do Visual Studio. No Visual Studio, os comandos são executados pela Package Manager Console (PMC). Também é possível usar `dotnet ef` pela linha de comando.

`Microsoft.EntityFrameworkCore.Tools` 10.0.16 está na Infrastructure para habilitar comandos PMC. `Microsoft.EntityFrameworkCore.Design` 10.0.16 está referenciado na Infrastructure e na API. A API é o projeto de inicialização usado pelas ferramentas.

### Projeto-alvo e projeto de inicialização

O **projeto-alvo** recebe os arquivos de migração gerados. O **projeto de inicialização** é compilado e executado em tempo de design para carregar configuração, modelo e serviços.

Neste serviço, a Infrastructure é o projeto-alvo porque contém o contexto e as migrações. A API é o projeto de inicialização porque chama o Bootstrap, que registra a Infrastructure. O ambiente `Development` permite à API carregar a configuração local, inclusive User Secrets.

Comando usado para gerar a migração inicial do OpenIddict:

```powershell
Add-Migration InitialOpenIddictSchema -Project Mantisse.Identity.Infrastructure -StartupProject Mantisse.Identity.Api -Context IdentityDbContext -OutputDir Persistence\Migrations -Args '--environment Development'
```

Comando usado para aplicar as migrações ao banco local:

```powershell
Update-Database -Project Mantisse.Identity.Infrastructure -StartupProject Mantisse.Identity.Api -Context IdentityDbContext -Args '--environment Development'
```

### Comandos e ciclo de vida

`Add-Migration NomeDaMigracao` compara o modelo EF Core atual com o snapshot da última migração. Gera uma classe com os métodos `Up` e `Down` e atualiza o snapshot. Gerar a migração não conecta ao banco nem altera suas tabelas.

`Up` descreve as operações para levar o banco ao novo estado. `Down` descreve as operações inversas previstas pelo autor da migração. `Down` não é executado automaticamente após `Up`; é usado quando se solicita voltar a uma migração anterior. O resultado depende do código gerado. Se a reversão remover estruturas que contêm dados, pode haver perda de dados.

`Update-Database` conecta ao banco configurado, consulta as migrações aplicadas e executa os `Up` pendentes em ordem. Para voltar a uma migração anterior, executa os `Down` necessários. Essa operação altera o esquema do banco e deve ser precedida pela revisão da migração.

`__EFMigrationsHistory` registra os identificadores das migrações aplicadas e a versão do EF Core. Na primeira execução, essa tabela ainda não existia. O EF Core criou o histórico, aplicou a migração e registrou seu identificador.

`Remove-Migration` remove a migração mais recente e atualiza o snapshot quando ela ainda não foi aplicada ao banco. Se já tiver sido aplicada, primeiro é necessário retornar o banco a uma migração anterior, avaliando o efeito sobre os dados. Não se deve apagar manualmente arquivos de uma migração aplicada sem alinhar banco, snapshot e histórico.

`Script-Migration` gera um script SQL com as operações de uma ou mais migrações para revisão ou execução controlada. Gerar o script não o aplica ao banco. A estratégia de implantação de migrações em produção ainda não foi definida; scripts revisáveis são uma opção a avaliar.

### Migrações já criadas e aplicadas

A migração `20261217224346_InitialOpenIddictSchema` criou `OpenIddictApplications`, `OpenIddictScopes`, `OpenIddictAuthorizations` e `OpenIddictTokens` no schema PostgreSQL padrão. Ela não criou um schema PostgreSQL separado.

A migração `20261222191251_AddAspNetCoreIdentitySchema` foi aplicada e conferida. Ela criou `AspNetUsers`, `AspNetUserClaims`, `AspNetUserLogins` e `AspNetUserTokens`. Não criou `AspNetRoles`, `AspNetUserRoles` nem `AspNetRoleClaims`. As tabelas OpenIddict permanecem no banco. O histórico registra as migrações aplicadas em `__EFMigrationsHistory`.

O `Down` descreve a reversão das operações de cada migração. A migração aplicada e o banco devem permanecer sincronizados; alterações destrutivas exigem cuidado com dados.

## 8. Estado atual da implementação

A solução `Mantisse.slnx` está organizada em `src` e contém `Mantisse.Identity.Api`, `Mantisse.Identity.Application`, `Mantisse.Identity.Bootstrap`, `Mantisse.Identity.Domain`, `Mantisse.Identity.Infrastructure` e `Mantisse.Identity.Domain.Tests`.

A API usa `net10.0` e OpenAPI. A solução compila. O servidor OpenIddict foi executado; metadados e JWKS foram verificados. ASP.NET Core Identity está registrado como backend e suas tabelas estão aplicadas no banco local.

O commit `b5748b8` registra a persistência de ASP.NET Core Identity e as migrações correspondentes. O usuário informou que `git status --short` estava limpo após o commit. A auditoria de pacotes da solução não identificou vulnerabilidades conhecidas nos seis projetos, segundo as fontes NuGet consultadas naquela execução.

Ainda não foram implementados ou testados: login de usuário, handlers OIDC, cadastro e recuperação de conta, emissão de tokens em uma jornada real, registro de clientes de aplicação, BFF, validação de tokens nas APIs, perfis e permissões comerciais, empresas/CNPJs, assinaturas e o fluxo de notificação do pagamento.

Ari conduz as alterações no repositório Windows `C:\Ari\Projeto_Git\mantisse`. Este ambiente não acessa nem altera diretamente esse repositório. As instruções devem permitir que Ari execute cada etapa localmente pelo Visual Studio.

## 9. Itens ainda em aberto

- Público inicial, jornada mínima e recorte final do MVP Mantisse.
- Critérios observáveis de avaliação comercial, relatório e revisão comparável.
- Modelo de empresas identificadas por CNPJ e relação entre usuário, empresa e produto.
- Modelo de assinatura, estados de acesso e efeitos de compra, renovação, cancelamento e inadimplência.
- Protocolo técnico dos eventos de pagamento, sua validação, idempotência e tratamento de falhas.
- Fluxo de convite, cadastro, recuperação de conta e confirmação de e-mail.
- Implementação de login por e-mail e aplicação da unicidade do e-mail no esquema.
- Relação entre `UserIdentity` do domínio e `IdentityUser<Guid>` do ASP.NET Core Identity.
- Perfis e permissões por aplicação e conta, e como serão representados nos tokens.
- Atribuições e controles do backoffice do Administrador Geral, incluindo proteções administrativas adicionais.
- Registro e configuração dos clientes OIDC de cada plataforma SaaS.
- Expiração, renovação e revogação de tokens; duração exata das sessões e regras de logout.
- Armazenamento e proteção das sessões no BFF.
- Hospedagem, implantação, alta disponibilidade e integração entre aplicações.
- Certificados e chaves de assinatura/criptografia em produção, incluindo armazenamento e rotação.
- Processo operacional de migrações em produção e revisão de scripts SQL.
- Mecanismo pelo qual as APIs obterão chaves e validarão tokens.
- Revisão da exposição de rede do PostgreSQL local.
- Necessidade futura de gateway e uso de mensageria fora do fluxo síncrono de autenticação.
- Hospedagem e orquestração dos componentes de IA.

## 10. Próxima etapa de desenvolvimento

A próxima etapa técnica é configurar o ASP.NET Core Identity para exigir e-mail único e ajustar o modelo EF Core para que `Email` e `NormalizedEmail` sejam obrigatórios, com índice único em `NormalizedEmail`. Em seguida, gerar e revisar uma migração nova antes de aplicá-la ao banco local. A confirmação de e-mail não será adicionada como requisito nesta etapa.
