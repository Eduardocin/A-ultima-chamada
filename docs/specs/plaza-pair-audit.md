# Mapeamento Before/After — 2026-11-01

O usuário solicitou localizar objetos que ficam presos em um estado e autorizou corrigir seu mapeamento. Validação solicitada: comparação visual dos estados, sem percurso no jogo nem nova execução de testes.

- **MAP-01:** ligar à apresentação da partida todos os objetos visíveis que já usam uma família com par aprovado. Incluir duplicações manuais e as luzes dos postes; não alterar desenhos, posições, colisores ou ajustes de telhados.
- **MAP-02:** manter os itens cujo estado é controlado pela investigação (carta, fotografia, portão) nos seus componentes. Itens sem variante, como caixas/barris/cercas, permanecem estáticos e são explicitamente registrados como lacuna de arte, sem inventar um mapeamento para outro objeto.
- **MAP-03:** comparar Before/After no Editor e renderizar mapa completo mais recortes oeste/leste. A prévia salva deve ser restaurada. Animações continuam exclusivas do Play; o Editor estava fora do Play quando o usuário apontou imobilidade.

Plano inline: `AgentScripts/PlazaPairAudit.cs` inventaria famílias/variantes e referências; `Repair` completa somente referências faltantes e remove slots com renderer vazio; `VisualComparison` alterna o painel existente, salva capturas e restaura a prévia. Salvar pelo Editor e registrar cobertura/limites em `docs/plaza-pair-audit-evidence.md`. Sem nova geração de arte, reconstrução de cenário, testes automatizados ou caminhada de teste.
