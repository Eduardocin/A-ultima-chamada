# Aurora Terrain v2 — preparação e amostra

**Goal:** importar os sprites modulares e produzir amostra comparável antes de substituir o terreno da praça inteira.
**Architecture:** novos assets e Tiles; cópia da cena existente com Tilemaps sobrepostos somente numa área 12×10. Apresentação Before/After por auxiliar de Editor, sem sistema de memória novo.
**Tech Stack:** Unity 6000.5.9f1, URP 2D, Tilemap e Pipeline existentes.
**Spec:** docs/specs/aurora-terrain-v2-sample.md. Escopo experimental explicitamente solicitado; expansão permanece sujeita ao gate visual do plano enviado.

## Execução

- [x] Ler os dois prompts, README do pacote e instruções do projeto; revisar o importador recebido.
- [x] Inventariar e copiar 146 PNGs, conferir dimensões, pares e hashes; registrar arquivos protegidos.
- [x] Configurar metadados pelo Editor, respeitando capability EditPivot; gerar 128 Tiles sem colisão e validar os 18 sprites de vegetação independentes.
- [x] Inspecionar painéis de alpha; criar a cópia de cena e a amostra 12×10 com máscaras NESW e dois arbustos.
- [x] Comparar estados, conferir células/posições/colisões e escala; capturar Game View com player e fonte.
- [x] Reabrir a cópia, conferir persistência, hashes protegidos e Console; registrar limites e apresentar o desenho de expansão.

Resultado: docs/aurora-terrain-v2-evidence.md. A amostra não equivale a aprovação visual do mapa inteiro. Expansão proposta em docs/aurora-terrain-v2-placement.md, aguardando revisão do usuário.

Arquivos: AgentScripts/AuroraTerrainV2Import.cs (importação/validação), AgentScripts/AuroraTerrainV2Sample.cs (autoria/evidência), Assets/Art/Environment/AuroraTerrainV2/{Before,After}, Assets/Tiles/AuroraTerrainV2, Assets/Scenes/PlazaTerrainV2Prototype.unity e meta, docs/aurora-terrain-v2-inventory.json, docs/evidence/aurora-terrain-v2, docs/aurora-terrain-v2-evidence.md. Não modificar cenas de origem, scripts de gameplay, controles, pacotes ou ProjectSettings.

Validação: contagens positivas, hash pixel a pixel preservado, 64 PPU, pares com geometria/pivô iguais; contrato de máscaras por direções conhecidas; 120 células de terreno, 13 de canteiro; comparação dos snapshots de atores e colliders entre estados; inspeção visual em 16:9, câmera 7,5. Não repetir a suíte inteira de gameplay para importação sem alterações nesses sistemas; executar verificação da cena experimental e as suítes afetadas se surgir regressão.
