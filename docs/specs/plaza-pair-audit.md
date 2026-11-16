# Mapeamento Before/After — 2026-11-01

O usuário solicitou localizar objetos que ficam presos em um estado e autorizou corrigir seu mapeamento. Validação solicitada: comparação visual dos estados, sem percurso no jogo nem nova execução de testes.

- **MAP-01:** ligar à apresentação da partida todos os objetos visíveis que já usam uma família com par aprovado. Incluir duplicações manuais e as luzes dos postes; não alterar desenhos, posições, colisores ou ajustes de telhados.
- **MAP-02:** manter os itens cujo estado é controlado pela investigação (carta, fotografia, portão) nos seus componentes. Itens sem variante, como caixas/barris/cercas, permanecem estáticos e são explicitamente registrados como lacuna de arte, sem inventar um mapeamento para outro objeto.
- **MAP-03:** comparar Before/After no Editor e renderizar mapa completo mais recortes oeste/leste. A prévia salva deve ser restaurada. Animações continuam exclusivas do Play; o Editor estava fora do Play quando o usuário apontou imobilidade.

Plano inline: `AgentScripts/PlazaPairAudit.cs` inventaria famílias/variantes e referências; `Repair` completa somente referências faltantes e remove slots com renderer vazio; `VisualComparison` alterna o painel existente, salva capturas e restaura a prévia. Salvar pelo Editor e registrar cobertura/limites em `docs/plaza-pair-audit-evidence.md`. Sem nova geração de arte, reconstrução de cenário, testes automatizados ou caminhada de teste.

## Ampliação aprovada — variantes de barris, caixas e cercas

Em 2026-11-01, após a publicação inicial do PR #8, o usuário solicitou criar as três variantes ausentes. Isso substitui a manutenção estática desses objetos em MAP-02; as demais exceções seguem seus controles próprios.

- **VAR-01:** criar After de PlazaWoodenBarrelBefore e PlazaWoodenCrateBefore, preservando forma, perspectiva e apoio; madeira reparada em tom quente e ferragens limpas. Before permanece intacto.
- **VAR-02:** criar After de PlazaIronFenceBefore, mantendo a mesma grade e pilares, com ferro limpo e vegetação verde/florida discreta no lugar das folhas secas. Não alterar o portão nem a abertura ou colisão da cerca.
- **VAR-03:** parear todas as instâncias presentes na cena aberta pelo Editor; preservar transforms, física, telhados e prévia do usuário. Largura visível e apoio ajustados no importador, com Point/alpha e GUIDs novos. Sem novos scripts runtime, dependências, testes automatizados ou percurso no jogo. Conferir as seis imagens de detalhe Before/After e cobertura de referências.

Direção visual local: aproveitar as imagens originais como alvo de edição para manter a identidade das peças. O pedido autoriza produzir e integrar as variantes; a escolha de tons quentes e flores discretas é uma decisão de composição, não uma nova regra narrativa.
