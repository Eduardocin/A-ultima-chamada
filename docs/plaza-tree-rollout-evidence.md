# Árvores e integração da Praça — evidência de 2026-11-01

Requisitos ARV-01..05, PR-01 e revisão NAR de 2026-11-01. Cena: `Assets/Scenes/PlazaTerrainV2Prototype.unity`, Unity 6000.5.9f1, branch `codex/aurora-large-map`. Evidências anteriores de três pistas/uma árvore são históricas; esta revisão usa fragmento e duas pistas.

- 62 árvores existentes (60 CherryTree e 2 LDHeroTree), 62 fases distintas; câmera explícita, dois materiais derivados e emissores locais. Pétalas a 0,22/s, máximo seis por árvore, somente After junto à câmera. Nenhum arbusto recebeu o componente.
- `EliasWalkAnimator` preserva o GUID e algoritmo da V2; `SpriteWalkAnimator` de development permanece intacto para as cenas legadas. Carta migrada para MemoryPickup, banco/foto para ClueObject com ClueManager explícito. HUD e fala da V2 indicam norte.
- `docs/evidence/plaza-tree-rollout/integrated-flow.json`: carta descobre a memória sem contar pista; banco/foto registram duas pistas; conversa com Caio recupera; portão abre e collider desliga. As consultas reais de interação e handlers E/Escape bloquearam/liberaram movimento. Os alvos foram alcançados por reposicionamento de teste, não por percurso humano.
- Observação em Play de dez amostras: frames 30→1084, 11 árvores emitindo no enquadramento, até 11 pétalas simultâneas observadas; 25 emissores distantes sem partículas. Before e disable limparam as pétalas. Limite de seis por emissor configurado e inspecionado.
- `PlazaNarrativeContentTests`: 1/1 passou (3,66 s). `EliasWalkTests`: 3/3 passaram (6,25 s), resultado em `elias-playmode.json`. A primeira execução passou 2/3: o teste supunha exatamente 28 passos de física, mas houve 29. A medição passou a usar o contador real do simulador, mantendo a exigência de 5 unidades/s e a tolerância original. Falha inicial preservada em `elias-timing-diagnostic.json`; runtime de movimento não foi alterado.
- Inspeção final da V2: zero scripts/referências ausentes; Console nativo sem erros/avisos e compilação válida. Buffer histórico da ferramenta contém mensagens de comandos anteriores; não confundir esse histórico com o Console atual.

Revisão final somente leitura não encontrou problema importante nos efeitos, ciclo Before/After, culling e guarda do NPC proprietário. Testes limitados ao conteúdo modificado; sem suíte geral, build ou CI. Aceite visual e percurso completo com teclado físico continuam com o usuário.

O PR #5 da FE-02 havia sido mergeado numa branch já integrada. Foi reapresentado corretamente no [PR #7](https://github.com/Eduardocin/A-ultima-chamada/pull/7), para development, sem reimplementar a FE-02 e sem merge remoto. O PR da Praça deve entrar após o #7. A revisão do #6 está em `pr-06-narrative-review.md`.

Praça publicada no [PR #8](https://github.com/Eduardocin/A-ultima-chamada/pull/8), base development. Inclui o histórico acumulado do mapa grande (não apenas os últimos efeitos). Snapshot e integração locais preservam os contratos atuais da equipe; nenhum PR foi mergeado. Revisão visual posterior dos 36 objetos está em `plaza-pair-audit-evidence.md`.

Telhados: o usuário retirou a correção do escopo após ajustá-los. A autoria de borboletas/vasos preservou o estado encontrado, incluindo seus telhados. Não retomar o helper experimental de telhados sem nova solicitação. Configurações locais, backups e caches permanecem fora dos commits.
