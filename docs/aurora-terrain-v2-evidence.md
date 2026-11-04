# Aurora Terrain v2 — importação e primeira amostra

Registro histórico da primeira amostra, 2026-10-23: V2-01 a V2-06. A cena foi posteriormente expandida conforme [evidências da expansão seletiva](aurora-terrain-v2-world-evidence.md); os números e imagens abaixo descrevem a etapa anterior.

Foram copiados 146 PNGs para Assets/Art/Environment/AuroraTerrainV2/{Before,After}, conservando bytes e nomes; dimensões e pares conferidos no inventário JSON. Importação pelo Editor: Single, 64 PPU, Point, sem mipmaps/compressão, alpha como transparência, geometria FullRect. Terreno com pivô central; vegetação com apoio compartilhado (0.5,0.125), igual no par. São 128 Tiles sem colisão e 18 sprites de vegetação independentes. O importador recebido foi lido, mas não instalado; o auxiliar em AgentScripts corrige pivôs e valida o resultado.

A cena PlazaTerrainV2Prototype é cópia pelo AssetDatabase da praça existente. Sobreposição limitada a x=-17..-6 / y=-5..4: 120 células, canteiro recortado de 13 células com máscaras NESW, três overlays e dois arbustos independentes (00 e 02). A cena foi salva em Before; a apresentação After foi demonstrada apenas em Play Mode e descartada ao sair. As ancoragens de Player, câmera, perímetro, HUD e ambiente existente foram comparadas com snapshot da origem.

## Evidências

- [Importação](evidence/aurora-terrain-v2/import-validation.json): 146 sprites, 128 Tiles, pixels preservados, geometria e pivôs pareados.
- [Amostra](evidence/aurora-terrain-v2/sample-validation.json): 120 células, 13 de canteiro, dois arbustos, geometria de colisão igual entre estados.
- [Before](evidence/aurora-terrain-v2/sample-before.png) e [After](evidence/aurora-terrain-v2/sample-after.png): Game View real em aproximadamente 16:9, câmera ortográfica 7,5, player em (-10,-2) e fonte original no mesmo quadro.
- [Frames Before](evidence/aurora-terrain-v2/capture-before.json): 2→7; [frames After](evidence/aurora-terrain-v2/capture-after.json): 16487→16492. Tempo de jogo avançou nas duas capturas. Posição controlada para comparação visual; não é evidência de percurso de navegação.
- [Arquivos protegidos](evidence/aurora-terrain-v2/protected-files.json): cena original/meta, ProjectSettings, build settings e manifestos de pacotes com os mesmos hashes da entrada desta etapa. Stage preservado.

Validações no Editor: direções N=1 E=2 S=4 W=8, máscaras isolada=0/interior=15/eixo norte-sul=5; células e referências de Tile; sprites e dois footprints iguais ao alternar estados; reabertura da cena após descartar a comparação e nova validação. A extensão automática de cellBounds até x=0 foi detectada e corrigida com CompressBounds; não foram afrouxadas as dimensões 12×10. Um nome de overlay foi corrigido para o nome real StoneDetail_XX antes da amostra final.

Conferência final: 146 PNGs e 146 metas; 128 Tiles e 128 metas. Console groundTruth sem erros/warnings atuais e compilationFailed=false; o histórico do Pipeline ainda registra erros dos testes anteriores e o timeout da primeira atualização, arquivados em Logs/AuroraTerrainV2/console-final.json. Não confundir histórico com erros atuais da amostra. Preset da Game View restaurado; amostra deixada em Edit Mode, Before, com fonte e controles originais preservados.

## Leitura visual e limites

O piso modular e a transição do canteiro são mais coerentes que o piso anterior; o retângulo de comparação permanece perceptível porque só a área experimental foi substituída. O restante da praça, incluindo o disco verde da fonte, é a composição anterior preservada e não representa a proposta final de terreno.

O pacote não resolveu todos os problemas de vegetação. Os painéis branco/preto/solo mostraram cortes e silhuetas incompatíveis em alguns pares: Shrub_03 Before é estreito, enquanto After contém trecho largo cortado; 01 apresenta contorno abrupto no Before; 04 contém fragmentos isolados; 05 muda bastante de silhueta. Eles não foram usados na amostra. Shrub_02 conserva aparência de clump com borda bastante regular; seu uso está limitado à avaliação, sem aceite para duplicação em toda a praça. Hedges foram importados, mas ainda precisam de seleção visual antes do uso em escala.

Não há memória/progressão/diálogo novo, troca automática do mundo, portão sul funcional ou loop de investigação implementado. O teclado físico continua pendente da etapa anterior. Nenhum pacote, render pipeline, Source antigo ou script de gameplay foi alterado. O teste antigo que ainda estava pendente foi cancelado; esta entrega não declara a validação final daquela revisão concluída.

Decisão posterior do usuário: aplicar as partes boas e adiar arbustos com recortes ruins. A execução seguinte segue a [spec FULL-01..06](specs/aurora-terrain-v2-expansion.md). Não marcar a sprint como concluída.
