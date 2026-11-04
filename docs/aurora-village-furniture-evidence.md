# Mobiliário Before/After — V2

2026-10-27. Spec MOB e as duas artes foram aprovadas pelo usuário («Sim aceito»). Integração somente em `Assets/Scenes/PlazaTerrainV2Prototype.unity`.

## Resultado

Os **11 bancos e 34 segmentos de mureta** agora têm pares explícitos no `VillageDecorPresentation`. Before usa os sprites antigos; After usa as duas novas peças aprovadas, seguindo a fonte. Os108 bindings anteriores foram preservados e45 adicionados, total153. Nenhum código runtime novo nesta correção.

Novos assets: `Assets/Art/Environment/Plaza/VillageFurniture/After/{BenchAfter,WallAfter}.png`, com metas geradas pelo Editor. PNGs/metas antigos, materiais, Transforms, Collider2D, profundidade, chão, água e controles preservados. Importação mantém largura de mundo e alinha a linha mais baixa de alpha≥128 ao apoio original: banco PPU125/pivô(108;8,96); mureta PPU86,44068/pivô(90;11,0745764). Sem escala não uniforme ou reamostragem dos PNGs.

O Editor protegeu a cena atual limpa em `Assets/_Recovery/BeforeVillageFurniture-20261027.unity`. `baseline.json` registra os45 objetos desta entrada; `final.json` registra cena salva, limpa, Before e fora de Play Mode. Conferência adicional:290 objetos originais e550 hashes protegidos da fase de jardins preservados, sem restauração histórica.

## Testes reais

| Execução Play Mode | Resultado | Evidência |
| --- | --- | --- |
| VillageFurniture antes de integrar | 0/2: bancos não mudam, zero ligações | `tests-red.json` |
| VillageFurniture após integrar | 2/2 | `tests-green.json` |
| Village completo após integrar | **11/11** | `tests-village.json` |

Testes novos verificam os45 objetos da cena salva, After→Before, desativação/reativação, posição/colisores/materiais/ordenação invariáveis, largura/apoio dos PNGs e referências completas. Os nove anteriores verificam vegetação, luzes, água, contato/afastamento, profundidade e493 caixas de circulação2×2 da V2. Nenhum mapa antigo ou suíte integral foi executado.

Capturas reais Play Mode: Before frame1151(6,84s), After frame8611(35,48s), contexto frame9278(38,88s). Avanço nos JSONs das capturas, sem exigir Game View em foco. Banco e muretas inspecionados juntos, com apoio consistente e passagem livre. Água/luzes coexistem pelo controlador já testado. Sem erro inesperado nos11 testes; não foi feito build de plataforma.

![Before no detalhe](evidence/village-furniture/before-detail.png)
![After no detalhe](evidence/village-furniture/after-detail.png)
![After no cenário](evidence/village-furniture/after-context.png)

## Cota e limites

Nenhuma geração adicional na integração. Uso3 para objetos: floreira, banco e mureta. Saldo37, sendo17 ainda autorizados para objetos e20 reservados ao personagem/animações; zero créditos pagos. Prompts/jobs/saldo em `docs/evidence/village-furniture` e `docs/pixellab-generation-budget.md`.

Esta correção abrange bancos e muretas. Outros props antigos, incluindo floreiras secas antigas e dois gradis da saída, não foram convertidos silenciosamente. A falha anterior do percurso V2 no ponto5(-21,96;9,96), próximo à árvore atualmente em(-21;11), continua registrada separadamente. Nenhuma posição ou critério foi alterado para esconder essa falha. Não declarar o percurso completo aprovado.

Revisão independente final concluída, sem achados Critical/Important/Minor. O revisor confirmou diff da cena de exatamente180 linhas adicionadas(45bindings), nenhum dado antigo modificado, PNGs idênticos às amostras por SHA256 e apoio calculado independentemente. Não foi necessária correção. Sem commit/push/PR/merge; alterações locais anteriores e stage preservados.


## Limites mantidos após revisão

- Percurso completo anterior permanece pendente: um bloqueio fora dos testes físicos continua possível.
- Mapas antigos/suíte integral excluídos por instrução do usuário: regressões externas à V2 não são certificadas.
- Sem build de plataforma: diferenças fora do Editor não foram verificadas.
- Demais props fora dos45 aprovados: alguns ainda conservam Before no After.
- Cadência contínua da água não reavaliada nesta extensão: coexistência e transições passam, mas as capturas não excluem falha de fluidez.
- Direção artística segue as duas artes aprovadas: a aplicação/apoio foi revisada; eventual mudança estética exige outra iteração.

Sem achados menores adiados desta revisão.
