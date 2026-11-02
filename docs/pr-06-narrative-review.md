# Revisão de compatibilidade — PR narrativo #6

Revisão solicitada pelo usuário antes do PR da Praça. [PR #6](https://github.com/Eduardocin/A-ultima-chamada/pull/6), branch `feature/narrativa-sprint-02`, SHA revisado `b82c5c9ed98d82c58bd55227d1128e73d3856ce0`, base development. Inspeção estática de 21 arquivos: helper de autoria, NarrativaTeste, sprites/diálogos de Osvaldo/Lucia e seis diálogos compartilhados. Sem executar a cena NarrativaTeste ou modificar/publicar comentários na branch do autor.

1. A quinta fala de CaioReady cita portão ao sul, coerente com PracaTeste e diferente da V2. Conteúdo revisado preservado em `evidence/plaza-tree-rollout/pr6-caioready-source.json`. A V2 ganhou `Assets/ScriptableObjects/Investigation/AuroraV2/CaioReadyNorth.asset`, com as falas do autor e somente a direção adaptada para norte. O asset compartilhado legado não foi modificado.
2. Osvaldo e Lucia usam InvestigationNpc com IDs diferentes do proprietário da memória (Caio). A implementação compartilhada exibiria “Mostrar pistas” para esses moradores no estágio Ready. Na branch da Praça, o prompt e a tentativa de reconstrução agora verificam o proprietário. Uma checagem real em Play com NPC de apoio temporário confirmou “Conversar”, diálogo aberto e memória ainda não recuperada; Caio recuperou em seguida.

Osvaldo/Lucia e NarrativaTeste não foram copiados para a V2 nesta alteração. O PR #6 continua independente e sem merge remoto; deve passar por aceite da cena do autor. A integração posterior reutiliza a correção de prompt e conserva as direções específicas de cada cena. Não há alegação de validação geral do PR #6 nem de seus novos sprites no Editor.

## Ajuste posterior da direção do portão — 2026-11-01

O usuário manteve a direção norte da V2 e autorizou adaptar somente esse trecho do roteiro. O asset próprio da V2 mantém o texto de CaioReady com a direção norte; a implementação não altera o branch nem integra o PR #6.
