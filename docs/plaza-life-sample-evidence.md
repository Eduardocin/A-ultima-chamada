# Amostra: árvore com vento/pétalas e Elias maior

2026-10-30. Implementação local na `codex/aurora-large-map`, conforme [spec aprovada](specs/plaza-life-sample.md) e [plano](superpowers/plans/2026-10-30-plaza-life-sample.md). Cena salva fora do Play, prévia After preservada. Sem commit/push; aceite estético do usuário pendente.

## Entrega

- **VIDA-01:** uma árvore, no jardim novo à direita — `Plaza/Environment/VillageDressing/FloralBorders/BedTree60`, (26.06, -1.05). Shader local derivado do Sprite-Lit instalado, conservando passes de iluminação 2D, normais e fallback. Amostragem da copa varia lentamente, com influência zero abaixo de 43% da altura do sprite. Material exclusivo da amostra; nenhum material ou pacote de terceiros alterado.
- **VIDA-02:** emissor `SamplePetals` nessa árvore, 0,7 pétala/s, limite de 12, somente no After durante Play. Na gravação foram observadas no máximo quatro simultâneas. Before e desativação limpam todas as partículas e zeram o vento ao desativar. Sem colisores ou áudio novos.
- **VIDA-03:** 20 sprites nativos derivados em `Assets/Art/Characters/Elias/Presentation/EliasVisual135.asset`, reutilizando texturas, recortes, nomes e pivôs dos quadros atuais. PPU 256→189,6296; altura visual 1→1,35 unidade. Apenas referências da instância V2 modificadas. Física, root Transform, velocidade, câmera size 7,5, script de animação, PNGs e prefab compartilhado preservados.
- **VIDA-04:** memória Amizade aciona o After e o efeito acompanha o sprite da árvore. Painel e autoria permanecem locais à cena. Sem expansão para as outras árvores.

## Evidências executadas

Uma observação consolidada em Play: [Before](evidence/plaza-life-sample/runtime-before.json) no frame 613, sem pétalas, vento mais fraco e Elias com 1,35 unidade de altura. Após reconstruir a memória diretamente pelo helper, foram capturados 48 frames reais, do frame 1323 ao 1807. [Registro After](evidence/plaza-life-sample/runtime-after.json) confirma variação de tempo do shader, pétalas, limpeza ao retornar a árvore para Before e limpeza/repouso ao desativar o componente.

[Comparação de pixels](evidence/plaza-life-sample/rendered-motion.json) entre dois renders: 5.218 pixels alterados na região da copa; zero na região amostrada do tronco inferior. A comparação usa PNGs originais antes da quantização do GIF; é uma verificação localizada, não uma medição de todo o mapa.

**Três testes existentes de caminhada passaram em 5,92 s**, filtro `EliasWalkTests`: quatro direções com ciclo/idle, empate diagonal/reabilitação e colisão com parede/retomada. [Resultado completo](evidence/plaza-life-sample/elias-walk-tests.json). Sem fixtures novas nem suíte ampla. O primeiro pedido síncrono foi recusado pela API antes de executar; somente a execução assíncrona efetivamente rodou os três testes.

[Validação da cena salva](evidence/plaza-life-sample/saved-validation.json): 20 frames com fator 1,35, mesmos pivôs/recortes/texturas, física/câmera/Transforms protegidos sem alterações, exatamente um efeito, zero scripts ausentes e zero erros de shader. A cena terminou salva e sem alterações pendentes. A criação do asset principal renomeou inicialmente o idle; seu nome original foi restaurado antes dos testes.

[Console final](evidence/plaza-life-sample/console-final.json): compilação válida, Console nativo atual sem erros. O histórico do Pipeline retém dois erros de compatibilidade do comando `editor status` emitido pela CLI, separados de erros do jogo; o comando disponível no pacote instalado é `editor_status`. Não houve atualização de ferramentas/pacotes para contornar isso.

Uma revisão estática independente dos arquivos da amostra não encontrou problemas acionáveis. Limitação dessa revisão: não substitui a observação real no Editor descrita acima.

## Prévia e uso

- [GIF da amostra](evidence/plaza-life-sample/tree-breeze-sample.gif), [imagem](evidence/plaza-life-sample/tree-breeze-sample.png).
- Elias, mesmo enquadramento: [tamanho anterior](evidence/plaza-life-sample/elias-original.png) / [35% maior](evidence/plaza-life-sample/elias-enlarged.png).
- [Manifesto dos 20 quadros](evidence/plaza-life-sample/elias-frames.json).

O GIF monta renders reais de Play usando câmera temporária de detalhe, size 5,3; isso não altera a câmera de jogo, que continua em 7,5. O Elias foi posicionado perto da árvore somente durante a observação. Os PNGs intermediários e o backup anterior estão em `Logs/PlazaLifeSample/`, fora do versionamento.

Para avaliar no jogo: abrir `PlazaTerrainV2Prototype`, dar Play e visitar a árvore no jardim à direita. O vento existe no Before; as pétalas aparecem após a memória. O teste do efeito acionou a recuperação diretamente e não equivale ao percurso completo de diálogos/pistas pelo teclado. Avaliação estética, intensidade desejada e eventual expansão ao restante do mapa ficam para o usuário.
