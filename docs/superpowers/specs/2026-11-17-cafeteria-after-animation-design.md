# Cafeteria — animações ambientais no After

Data: 2026-11-17. Status: desenho e plano aprovados pelo usuário em 2026-11-17; primeiro lote em execução, aceite visual separado.
Base: `docs/specs/sprint-05-cafeteria.md`, especialmente S05-TRANS, S05-CLUES e S05-INTG.

## Intenção e decisões

Dar vida ao ambiente restaurado, começando pela substituição das notas musicais e pelo vapor da cafeteira. O usuário determinou: **movimento novo somente no After**, após recuperar `Memory_music` com Dona Marta. Os idles e controles já existentes permanecem como estão; a regra não congela personagens.

A proposta apresentada inclui cinco elementos: notas, cafeteira, disco da vitrola, xícaras e plantas pendentes. O plano contempla esses cinco elementos, com validação visual do primeiro lote antes de produzir os demais. Quantidades e tempos abaixo são propostas técnicas do agente para revisão, não decisões previamente atribuídas ao usuário.

## Requisitos

- **CAF-A01 — Estado:** iniciar/recarregar em Before, sem notas, vapor ou novos movimentos ambientais. Descobrir a memória ou obter pistas não ativa efeitos. Recuperar uma memória diferente não ativa efeitos. Somente `state.IsRecovered(Memory_music)` libera o conjunto; desativar o controlador oculta camadas e restaura apresentação estática.
- **CAF-A02 — Notas:** substituir o bloco atual de símbolos por notas individuais pequenas, saindo da corneta, subindo em curvas suaves e desaparecendo. Máximo de três símbolos visíveis simultaneamente; intervalo perceptível entre emissões; sem clave gigante ou halo pulsante substituindo o movimento. Ciclo proposto: 24 quadros a 12 FPS, com quadros vazios para respiro. Transparência real e origem alinhada à corneta.
- **CAF-A03 — Vapor:** cafeteira com emissões pequenas/intermitentes; somente a xícara avulsa existente (`DeskTeacup`) recebe vapor, registrada por referência explícita; a inspeção confirmou que não há segunda xícara avulsa e a montagem será preservada. Máquina e louças imóveis; vapor fino, sem esconder pistas. Cafeteira: 24 quadros a 12 FPS; xícaras: 24 quadros a 12 FPS, fase 0,8 s. Máquina e xícaras podem compartilhar a linguagem visual, mas têm folhas próprias para controlar o volume.
- **CAF-A04 — Vitrola:** somente o disco no prato gira na perspectiva existente. Corneta, braço, renda, móvel e colliders permanecem imóveis. Não girar `VinylRecord.png`, pois ele contém a capa. Ciclo proposto: 16 quadros a 8 FPS, sem acelerar a mobília ou variar seu acabamento.
- **CAF-A05 — Plantas:** animar somente a folhagem de `HangingVine`, com raiz fixa, desvio máximo de dois pixels na resolução nativa e fases diferentes entre instâncias. Ciclo proposto: 16 quadros a 4 FPS. Vasos, paredes e flores das mesas permanecem estáticos.
- **CAF-A06 — Integração:** preservar a cena local modificada, layout, 768 células, pares Before/After, sprites fonte, pivôs dos apoios, colisões, três pistas, Dona Marta, HUD, diálogos, porta e áudio. Sem renderizadores estáticos duplicados sob a mesma região animada. Novas camadas sem colliders e com sorting ligado ao apoio. Aceite visual no tamanho real de jogo e evidência temporal de avanço de frames.
- **CAF-A07 — Entrega:** Unity `6000.5.9f1`; namespace `UltimaChamada`; sem atualizar pacotes, URP ou ProjectSettings. Cenas e importação por API do Unity, nunca YAML manual. Builders, backups, candidatos rejeitados e scripts de geração ficam em `.superpowers/`, fora de `Assets` e do commit; assets finais entram com `.meta`.

## Abordagens

1. **Sequências PixelLab e camadas locais — recomendada:** reutilizar o reprodutor de quadros existente e controlar tudo pelo estado de Música. Notas/vapor são sobreposições; disco e folhagem substituem somente as regiões animadas. Evita repetir a solução de mover o objeto inteiro ou pulsar halos.
2. **Movimentar os sprites atuais por código:** rápido, mas mantém as notas agrupadas e faz móveis/capas/folhas inteiras se moverem inadequadamente. Não recomendado.
3. **Regenerar o cenário inteiro:** mais caro e ameaça preservar a montagem e o acabamento atual. Fora do escopo.

O usuário solicitou avançar ao plano após a recomendação de PixelLab; o plano usa a abordagem 1, sujeita à sua revisão final. O usuário aprovou a execução e depois dispensou reviews adicionais: evidências técnicas e visuais serão apresentadas diretamente a ele para aceite.

## Composição e responsabilidades

Reutilizar `TowerSpriteSequence` como reprodutor de Sprite[]: apesar do nome, ele não depende da Torre. Não renomear nem modificar essa classe nesta revisão. Um novo `CafeteriaAmbientPresentation` controla o estado, tempo, fases e renderizadores estáticos substituídos. Não usar o controlador da Torre, que contém responsabilidades de materiais desnecessárias aqui.

Notas e vapor usam sprites transparentes locais. Para vitrola/plantas, cada sequência contém o asset completo recomposto: região imóvel copiada do original e somente disco/folhagem alterados. O renderizador original fica visível em Before e é substituído pela sequência em After. O movimento é produzido no PixelLab; a importação pela API do Unity recompõe os pixels imóveis exatos a partir do original, pois a exportação PixelLab normaliza alfa quase opaco. Não há redesenho desses pixels nem alteração dos fontes. Os arquivos fonte não são sobrescritos. Se não for possível manter a área imóvel e o acabamento, parar nessa família e apresentar a limitação, sem aceitar deformação como solução.

O novo controlador fica fora de `UnlockedAfterVisuals`. O objeto legado `GramophoneMusicNotes` é removido pela API do Editor, mas `MemoryGate.openVisuals` e a arte da porta continuam intactos. `PlazaNarrativePresentation` mantém os pares dos renderizadores originais; o controlador só alterna visibilidade e anima suas novas camadas.

## Aceite e limites

Testes determinísticos cobrem ativação, isolamento por memória, ciclo de vida e restauração dos sprites. PlayMode cobre a cena salva e o fluxo real de interação. Verificar alfa, repetição, acabamento, origem, volume e sorting no jogo. Todos os novos efeitos devem permanecer invisíveis/congelados em Before.

Sem áudio novo, NPCs extras, iluminação global, movimento de móveis, mudança narrativa ou reconstrução do mapa. Prioridade: notas + vapor da máquina; depois disco, vapor das xícaras e plantas. Se o primeiro lote não ficar bom, corrigir antes de gastar gerações nas famílias restantes.

## Decisões de execução

O usuário aprovou a intensidade V2 de notas/vapor. Native draw de folhagem excedeu 1024MB no serviço mesmo com quatro poses; adotada onda somente nas cores das folhas com raiz e área imóvel recompostas exatamente. Na vitrola, a rotação é representada pelos reflexos dos sulcos e marca no rótulo em perspectiva; pino e todo o suporte conservam pixels originais. O usuário autorizou explicitamente o envio de `Gramophone.png` ao PixelLab. Não serão chamados reviewers independentes, conforme sua orientação.

## Aceite final — 2026-11-17

O usuário aprovou o resultado integrado e autorizou commit, push e PR conjunto com a Torre. Verificação dirigida: 27/27 EditMode e 16/16 PlayMode. A autorização não inclui merge.
