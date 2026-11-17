# ADR-012 — Recomposição modular e animações da Torre

Data: 2026-11-16.
Status: aceita pelo usuário com a aprovação integral do [desenho](../superpowers/specs/2026-11-16-tower-visual-revision-design.md). Implementação local com fix dos bloqueadores; ver [validação e pendências](../sprints/sprint-06-commit-preparation.md).
Requisitos: TOW-R01 a TOW-R06; complementa S06-ENV e substitui a apresentação anterior de S06-ANIM/S06-TRANS.

## Contexto

O usuário considerou as animações ruins e a montagem distante das referências. Escolheu preservar os assets atuais e ajustar arquitetura, proporções e atmosfera. Especificou balanço do sino para frente/trás, como um sino normal, e solicitou animações no PixelLab.

## Decisão

Recompor o salão modularmente no Unity com laterais fechadas e cantos inclinados, preservando a grade 32 × 24, assets e gameplay. Calibrar escalas pelo personagem; acrescentar sombras de contato e iluminação local. Separar o corpo animado do sino da estrutura imóvel e usar sequências do PixelLab para o balanço pendular em profundidade e os efeitos secundários definidos no desenho. O ambiente Before permanece estático, com as exceções já existentes explicitadas na spec.

## Alternativas

Arquitetura composta em imagens maiores permitiria controlar emendas, mas dificultaria ajustes futuros. A recomposição modular foi escolhida pelo usuário por aproveitar a estrutura existente e manter ajustes por objeto.

## Consequências

A regra anterior de deslocamento horizontal do sino e o uso isolado de pulsação de alfa não atendem ao comportamento revisado. O plano de 2026-11-15 permanece histórico. O limite de 256 × 256 dos caminhos consultados do PixelLab exige validar o sino no tamanho real antes do lote de efeitos. Divergências narrativas preexistentes são registradas separadamente e não autorizam alterações de IDs nesta revisão. É necessário preservar o trabalho local e o estado não salvo do Editor antes de executar a montagem.

A aprovação deste desenho não constitui aceite visual da implementação nem dispensa a revisão do plano e a escolha de execução exigidas pelas skills usadas na sessão.

Complemento durante a execução: o usuário autorizou alteração somente de acabamento do sino animado. Selecionado um ciclo consecutivo da primeira geração do PixelLab, preservando os originais estáticos; qualidade do movimento e fixação do eixo continuam sujeitas à validação real e ao aceite visual.

## Ajuste de entrega — 2026-11-17

O usuário autorizou o fix e a retirada dos builders de mapa e demais auxiliares que não pertencem ao jogo. A cena salva é a fonte da montagem entregue. Builders/importador temporários, efeitos legados desativados e seus testes foram arquivados localmente fora de `Assets` e do commit. O reparo recupera somente pickup/UI e limpa vínculos órfãos, preservando os demais ajustes atuais. O usuário concedeu aceite visual final em 2026-11-17 e autorizou commit e push da branch `codex/torre`.
