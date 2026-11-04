# ADR-011 — Conciliação do PR 8 com development

Data: 2026-11-03. Status: decisão aprovada pelo usuário nesta sessão e plano autorizado para execução.

## Contexto

O PR 8 (`e6fd7af`) apresenta carta, bilhete e fotografia como três pistas da memória Amizade. A development (`3fef6b6`) incorporou FE-02 e UI01/UI02: cartão de memória, revelação de texto e áudio provisório. As cenas e o conteúdo divergiram. O usuário informou que seu playtest da branch do PR 8 ocorreu bem, antes desta integração, e determinou que não executássemos testes por ele.

## Decisão

O usuário escolheu “Manter a interface atual do PR 8” e aprovou o plano de resolução. PracaTeste e PlazaTerrainV2Prototype conservam o HUD de checklist, o layout e três pistas (`fragment`, `note`, `photo`). A carta descobre Amizade e registra `fragment`. A PracaTeste mantém saída sul; a V2 mantém saída norte.

Esta decisão substitui, para essas duas cenas, a instalação do cartão prevista em UI01-REPLACE e as menções a duas pistas do adendo UI01/ADR-006. O histórico das entregas anteriores permanece válido para as revisões em que foi registrado. O componente de cartão e suas regras puras permanecem no projeto para uso opt-in, sem ligação nas cenas aprovadas. Seu teste de layout dependente de uma cena com cartão passa a Explicit, assim como suas capturas; os testes isolados continuam disponíveis.

InvestigationObjective conserva o contrato sem contagem usado pelo cartão. InvestigationHudView preserva os textos do PR 8, inclusive contagem parcial e orientação para Caio, em sua apresentação própria. ClueData e MemoryData preservam os campos novos exigidos pelos consumidores de development, sem reescrever o conteúdo narrativo aprovado do PR 8.

As mudanças compatíveis de UI02 são preservadas: revelação do diálogo, áudio provisório na PracaTeste, referência Foundation instantânea e configurações de build já integradas pela equipe. Não se executa build nesta resolução. Não se atualizam pacotes ou Editor.

## Validação e limites

A resolução recebe apenas conferência estática. Nenhum Test Runner, Play Mode, build ou playtest foi executado nesta integração. O playtest informado pelo usuário não é evidência pós-integração. Commit, push e merge remoto não fazem parte desta execução. O achado de apresentação Before/After da revisão anterior não está sendo corrigido neste escopo.
