# Mantisse — decisões do projeto

## Produto e desenvolvimento

O Mantisse é uma aplicação web para apoiar o aprendizado de vendas complexas, considerando o produto, a metodologia e o objetivo da simulação. O propósito é desenvolver o vendedor, sem punição ou competição.

A stack escolhida é ASP.NET Core com C#, PostgreSQL, Python e Angular. A interface web será adaptável a telas de desktop e dispositivos móveis. Recursos PWA, como instalação pela tela inicial, são uma camada adicional. Aplicativo mobile nativo fica para depois.

O desenvolvimento seguirá orientação DDD. Ari conduz a execução e prefere apoio didático, passo a passo. O MVP será profissional e destinado à produção; a abordagem didática não implica atalhos de qualidade ou segurança.

Agentes de IA fazem parte da visão do produto. Onde serão hospedados e como serão orquestrados ainda não foi definido. A preferência é desenvolver e operar serviços próprios sempre que viável, evitando dependências desnecessárias de terceiros. Componentes e bibliotecas consolidados do ecossistema .NET podem ser usados para mecanismos críticos de segurança.

## Serviço de identidade e acesso

O serviço gerenciará identidades e perfis, validará identidade e permissões e dará suporte à autenticação de chamadas às APIs. A autenticação será baseada em JWT.

Inicialmente, o serviço ficará no repositório `morato-labs/mantisse`, com responsabilidades próprias. Extraí-lo para outro repositório ou implantá-lo de forma independente poderá ser avaliado depois. A decisão sobre repositório não define a topologia de implantação.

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

## Em aberto

- Recorte final do MVP Mantisse e critérios observáveis para avaliar a competência comercial.
- Fluxos de cadastro e login, armazenamento de credenciais e regras de autorização detalhadas.
- Validade, renovação e revogação de tokens; duração exata das sessões e regras completas de encerramento.
- Armazenamento de sessões no BFF e sua proteção no servidor.
- Confirmação de conta, recuperação de senha e solução confiável de envio de e-mail antes do lançamento, caso esses fluxos sejam oferecidos.
- Integração entre aplicações e topologia de implantação do serviço de identidade.
- Necessidade futura de gateway e uso de mensageria fora do fluxo síncrono de autenticação.
- Hospedagem e orquestração dos componentes de IA.



## Perfis comerciais, backoffice e acesso às APIs

Os perfis comerciais são padrões definidos pelo sistema. O administrador comercial (gerente) não pode alterar os perfis nem suas permissões. Esses perfis controlam somente o acesso às funcionalidades e aos recursos do Mantisse; não concedem acesso à infraestrutura, ao banco de dados diretamente ou aos arquivos de código.

O backoffice do Mantisse será acessível somente ao proprietário do produto. O acesso operacional à infraestrutura, aos bancos de dados e ao código permanece separado e é gerenciado fora dos perfis comerciais do Mantisse.

Toda chamada protegida à API deverá apresentar um token de acesso de sistema válido. A API validará o token e verificará se a ação solicitada está autorizada para o usuário. Se o token for inválido ou a permissão necessária não estiver concedida, o acesso será negado.

No fluxo do BFF, o token apresentado à API deverá identificar tanto o usuário autenticado quanto o BFF que realiza a chamada. O serviço de identidade emitirá esse token; o BFF o manterá no servidor, e o navegador receberá somente o cookie seguro da sessão. O `client_secret` permanecerá protegido no servidor e não será exposto ao navegador.

A decisão é conceitual: o fluxo OAuth específico para emitir esse token ainda será definido na etapa técnica. O token comum de Client Credentials, isoladamente, identifica o BFF, não o usuário.
