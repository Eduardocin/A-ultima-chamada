# Revisão visual da Praça — 2026-10-30

Escopo solicitado pelo usuário por três imagens, com correção posterior explícita: a construção deve mudar após a transformação. Execução autorizada nesta conversa, mantendo a linguagem visual existente.

- **JAR-01:** `TerraceMarketStall`, em (24, -13), conserva o sprite atual no Before e recebe uma variante restaurada no After. Preservar posição, escala, apoio e colisão; integrar a troca do painel e da memória.
- **JAR-02:** acrescentar jardim ao redor da árvore isolada `VillageDressing/FloralBorders/BedTree60`, em (26.06, -1.05), usando grama com borda e flores existentes. Vegetação seca no Before e restaurada no After.
- **JAR-03:** acrescentar jardim no trecho escuro abaixo do banco do jardim oeste, identificado na terceira imagem. Preservar o banco (-23.09, 5.24), Caio (-20.69, 4.14), fotografia (-19.09, 2.24) e acesso às pistas.
- **JAR-04:** preservar caminhos, portão, controles, animação do Elias, demais objetos e configuração global. Canteiros baixos sem novos colliders; apresentação reversível nos mesmos footprints.

Escolhas locais de composição: canteiro arredondado de aproximadamente 5×5 tiles ao redor da árvore; canteiro arredondado de aproximadamente 7×6 tiles no oeste, abaixo do banco e afastado de Caio/fotografia. Reutilizar as famílias Grass/GrassOnStoneCurbed e FloweringShrub; sem geração de novas plantas.

## Plano de implementação

1. `AgentScripts/PlazaGardenRevision.cs`: preservar baseline da cena aberta, importar variante da construção pelo Editor e fazer autoria localizada dos dois canteiros na Tilemap existente. Não reconstruir o mapa.
2. `Assets/Art/Environment/Plaza/LevelDesign/LDMarketStallAfter.png` + meta: variante da construção gerada a partir do sprite atual; importação com filtragem Point e dimensões físicas equivalentes.
3. `Assets/Editor/Aurora/PlazaPresentationPairs.json` e referências serializadas da cena: acrescentar o par da construção e os tiles usados à apresentação narrativa; acrescentar flores ao apresentador decorativo existente.
4. `Assets/Scenes/PlazaTerrainV2Prototype.unity`: salvar alterações pelo Editor, mantendo o estado de prévia encontrado.
5. Uma checagem final consolidada: Before→After→Before, referências e colliders preservados, tiles externos intactos e capturas reais dos três pontos. Sem nova suíte de testes, conforme preferência do usuário. Registrar limitações e aceite visual pendente.

Evidências: `docs/evidence/plaza-garden-revision/`. A conferência das imagens localizou a terceira referência no oeste (não no pátio sudeste). Não alterar a investigação para acomodar o jardim.
