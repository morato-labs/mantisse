# Mantisse — decisões do projeto

## Produto e desenvolvimento

- O Mantisse apoia o aprendizado de vendas complexas contextualizado ao produto, à metodologia e ao objetivo da simulação. Não deve punir nem criar competição entre vendedores.
- Stack escolhida: ASP.NET Core com C#, PostgreSQL, Python e Angular como PWA. Mobile fica para depois.
- O desenvolvimento seguirá orientação DDD. O usuário conduz a execução; o apoio será didático e passo a passo.
- Agentes de IA fazem parte da visão. Hospedagem e orquestrador ainda não foram definidos.

## Serviço de identidade e acesso

- O serviço gerenciará identidades e perfis, validará identidade e permissões e autenticará chamadas às APIs.
- A autenticação será baseada em JWT.
- Cada identidade tem um perfil; um perfil pode estar associado a várias identidades. Cada perfil reúne permissões que autorizam ações.
- No backend ASP.NET Core, endpoints e ações serão protegidos por autorização, usando `[Authorize]` e políticas de permissão quando apropriado.
- Inicialmente, o serviço ficará no repositório `morato-labs/mantisse`, com responsabilidades próprias. Extração para outro repositório ou implantação independente ficam em aberto; o repositório compartilhado não define a topologia de implantação.
- Como a interface PWA/mobile refletirá permissões será definido depois. A API é responsável por autorizar as operações.

## Direção em discussão para o MVP

- Jornada empresarial considerada: gestor compra e configura uma avaliação, envia-a aos profissionais e recebe análise do processo comercial, do produto e de oportunidades.
- O vendedor recebe relatório próprio, com pontos fortes e plano de melhoria; algumas observações podem ser exclusivas do gestor.
- Está proposta uma revisão gratuita: na modalidade individual, o vendedor agenda; no plano empresarial, o gestor define o envio com pelo menos uma semana para prática do plano.
- Essa direção não fecha o escopo final do MVP nem os critérios de avaliação.

## Em aberto

- Recorte final da primeira versão e critérios observáveis de avaliação.
- Fluxos, permissões detalhadas, armazenamento de credenciais, validade, renovação e revogação de tokens, cache e integração entre aplicações.
- Detalhes de implantação e hospedagem dos componentes de IA.
