# PLAZA-DRESS — Composição artística da praça explorável

Status: aprovada pelo usuário pela resposta «Vamos continuar», após apresentação e link desta especificação. Plano aprovado pela resposta «Sim»; extração concluída e composição aplicada, em validação integrada.

## Objetivo e base verificada

Preencher visualmente a praça 64×48 com imagens das pranchas já fornecidas, tornando as regiões reconhecíveis por seus objetos. O usuário observou que o mapa apresentado ainda não continha a composição artística completa do plano original.

O projeto já possui nove sprites aceitos, uma cena comparativa Before/After e PlazaExplorationPrototype com piso, fonte, árvores, bancos, postes, movimento e câmera. A etapa anterior foi validada com 17 testes EditMode e 37 PlayMode; teclado físico permanece pendente por decisão do usuário. Isso não equivale à conclusão da arte da praça.

Triagem atual: [segunda seleção de imagens](../plaza-art-expansion-candidates.md). Fontes originais preservadas, sem sprites novos extraídos nesta preparação.

## Recorte aprovado

Trabalho de composição sobre o fluxo existente de importação e autoria. Não cria subsistemas, controles, eventos ou nova arquitetura de runtime.

### PLAZA-DRESS-01 — Seleção e qualidade dos sprites

Extrair das pranchas existentes um conjunto Before composto por: duas fachadas comerciais diferentes; jardineira, vaso, arbusto e sebe secos; muro, cerca e portão fechado; caixa e barril. Mesa, folhas e borda de pavimento são candidatos complementares, usados somente se aprovados visualmente.

Recortes devem conservar contornos completos, ter margem transparente utilizável e excluir peças vizinhas. Inspecionar cada candidato sobre branco, preto e piso real, na resolução original e na escala prevista de exibição. Registrar retângulo medido, fonte/hash, tratamento, dimensões, PPU, pivô, destino, aceite ou rejeição. Preservar todos os nove sprites aceitos e os originais.

Se um elemento obrigatório não produzir um recorte limpo, registrar a limitação e apresentar uma alternativa da própria prancha antes de alegar conjunto completo. Geração/reconstrução por IA não integra esta proposta; tratamento que exija redesenho precisa de decisão separada.

### PLAZA-DRESS-02 — Importação e escala

Novos derivados em Terrain, Props, Vegetation ou Structures conforme a responsabilidade, com nomes ingleses e sufixo Before. Importar pelo Editor como Sprite, Point, sem compressão e sem mipmaps. Medir PPU pelo tamanho físico pretendido em relação ao player de uma unidade; conservar proporção com escala uniforme e pivô de apoio no chão.

Não impor 16×16 nem modificar os importadores dos sprites existentes. Registrar as medidas aceitas no catálogo e revisar fachadas/portas, vasos e mesa ao lado do personagem antes de compor o mapa.

### PLAZA-DRESS-03 — Composição das cinco regiões

Modificar a cena existente PlazaExplorationPrototype, preservando seu GUID e criando backup antes de qualquer escrita. SampleScene e PlazaArtPrototype permanecem intactas.

- **Fonte:** conservar o marco central e os quatro bancos; acrescentar jardineiras e detalhes junto às áreas de estar, mantendo a volta da fonte livre.
- **Jardim:** conservar as três árvores; acrescentar arbustos/sebes secos, jardineiras e pequenos trechos de delimitação, formando canteiros reconhecíveis.
- **Comércio:** colocar duas fachadas diferentes na região reservada, com caixas, barris e vasos próximos aos apoios. Portas serão cenário sem entrada funcional. Incluir mesa somente se houver área de circulação livre.
- **Investigação:** conservar o banco e seu ponto de chegada; compor um pequeno recanto com vaso e delimitação, sem inserir pistas ou mensagens de interação.
- **Saída:** colocar portão fechado e trechos laterais de muro/cerca junto à borda norte. Manter o destino caminhável (0,21) acessível e a indicação de ausência de transição.

Distribuição deve privilegiar agrupamentos coerentes e espaços de circulação. Não declarar densidade ou acabamento final. A dimensão permanece 64×48, com 3072 células de chão; o piso existente continua válido. Bordas/folhas adicionais podem delimitar regiões sem criar chão duplicado ou grandes retângulos de transparência defeituosa.

### PLAZA-DRESS-04 — Circulação, física e oclusão

Preservar spawn (0,-18), os cinco pontos de chegada e as rotas do layout anterior com pelo menos duas unidades livres. Novos objetos sólidos usam Collider2D somente na projeção da base; fachadas bloqueiam seu apoio, sem colidir com toda a altura da imagem. Folhas no chão são decoração sem colisão. Reutilizar WorldDepthOrder nos objetos elevados.

Manter velocidade local 5, câmera 7,5, limites, InputActions, scripts de Player e perímetro atuais. Se houver necessidade de deslocar um objeto existente ou mudar uma rota, registrar a decisão antes de executar; não afrouxar o critério para fazer teste passar.

### PLAZA-DRESS-05 — Transformação e conteúdo

Estado único Before. Os pares After existentes continuam preservados. Esta etapa não implementa transformação, memória, portão desbloqueável, transição, NPC, pistas, diálogo, animação ou personagem final. As fachadas aplicadas serão cenário provisório utilizável para avaliação, sem sugerir comércio funcional.

### PLAZA-DRESS-06 — Validação e evidências

Assets/cena/prefabs serializados serão criados ou editados pelo Unity Editor/ferramentas suportadas, com `.meta` e GUIDs preservados. Não alterar Editor, pacotes, render pipeline, configurações globais ou build settings.

Validar referências, sprites, footprints e ausência de scripts faltantes; testar rotas de duas unidades e contato/afastamento dos novos tipos de sólido. Executar regressões de câmera, ordenação, entrada e movimento. Testes devem exercitar a cena real, não somente repetir coordenadas do catálogo.

Em Play Mode, percorrer as cinco regiões sem teleporte, passar à frente/atrás de novos objetos, conferir fachadas e portão, HUD e câmera em 16:9/4:3. Salvar, reabrir e repetir a inspeção de persistência. Registrar Console, resultados e capturas da visão geral e das regiões. Incluir comparação com a visão geral anterior para demonstrar a composição adicionada.

Preservar alterações locais e stage. Backup/restauração de ferramentas de verificação deve abranger cena, dispositivos e opções temporárias. Sem commit, push, merge ou publicação. Teclado físico pendente continua explicitamente pendente até execução do usuário.

## Critérios de aceite

1. Conjunto obrigatório de PLAZA-DRESS-01 extraído, catalogado e aprovado visualmente, ou limitações específicas apresentadas sem declaração de conclusão.
2. As cinco regiões têm a composição descrita em PLAZA-DRESS-03, visível em capturas reais do Editor.
3. Rotas de duas unidades e pontos de chegada continuam acessíveis; novos sólidos colidem pela base e permitem afastamento.
4. Escala e oclusão coerentes com o personagem, sem recortes cortados, fragmentos vizinhos ou distorção de proporção.
5. Cena salva/reaberta com referências válidas; testes relevantes passam, Console sem erros introduzidos, configurações e assets protegidos preservados.

## Decisões aprovadas e próximo gate

Integrar os candidatos viáveis diretamente na praça explorável atual, no estado Before, preservando comportamento e rotas. Seleção técnica pode rejeitar peças ruins conforme os critérios acima; as exigências de qualidade não serão reduzidas. O usuário aprovou esse recorte após receber a spec. O próximo gate é a revisão do plano escrito, conforme AGENTS.md e a skill writing-plans utilizada na sessão.

Plano: [composição artística da praça](../superpowers/plans/2026-10-22-plaza-visual-dressing.md). O método de execução nativo adotado na sessão permanece preservado.
