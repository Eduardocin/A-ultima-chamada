# PLAZA-ART — Amostra de arte e protótipo visual da Praça

Status: aprovada pelo usuário em 2026-10-22; amostra e cena implementadas e verificadas no Editor, com evidências e limitações registradas; versionamento pela equipe pendente.
Data: 2026-10-22.
Fonte: texto «Organização e integração do Tileset da Praça» fornecido pelo usuário.

## Intenção e decisões confirmadas

Transformar as referências da Praça em uma amostra pequena de assets reutilizáveis e avaliar sua composição numa cena separada. O usuário confirmou em 2026-10-22: seguir neste checkout com protótipo visual separado.

Este checkout possui SampleScene e os scripts de movimento da fundação, mas não PracaTeste, StateSpriteSwap, MemoryGate, interação com Caio ou recuperação de memórias. A autorização de continuar neste checkout não significa que esses sistemas estejam implementados.

Os originais já foram transferidos e preservados. O inventário está em `../plaza-art-inventory.md`; hashes em `../plaza-source-manifest.json`.

## Abordagens consideradas

1. **Recomendada: amostra pequena e cena de avaliação.** Validar piso, banco, poste, árvore e fonte antes de expandir. Reduz retrabalho diante dos problemas de alpha e escala.
2. **Extrair todas as pranchas primeiro.** Produz um catálogo maior, mas multiplica tratamentos antes de provar consistência visual.
3. **Usar uma composição inteira como fundo.** Permite avaliar rapidamente a direção artística, mas não entrega os objetos reutilizáveis solicitados.

## Requisitos aprovados

### PLAZA-ART-01 — Preservação e rastreabilidade

Preservar os 7 PNGs originais e seus hashes. Derivados terão nomes em inglês e registro da origem, retângulo do recorte em pixels, tratamento aplicado, dimensões, PPU e pivô. Não apagar a duplicata original.

Aceite: hashes dos originais iguais ao manifesto; cada derivado possui uma entrada no catálogo e seu `.meta` gerado pelo Editor.

### PLAZA-ART-02 — Amostra de extração

Preparar um piso simples e pares visuais de banco, poste, árvore e fonte: até 9 sprites iniciais. Usar as duas primeiras pranchas de peças indicadas no inventário. Criar apenas as pastas utilizadas entre Terrain, Props, Vegetation e Structures; usar sufixos Before/After nos nomes dos pares.

Cada candidato será avaliado sobre branco, preto e o piso selecionado. Rejeitar recortes que invadam peças vizinhas, cortem silhuetas ou mantenham franjas coloridas perceptíveis na escala de exibição. Um candidato rejeitado fica documentado, sem fingir que completa o conjunto; substituição por redesenho ou geração nova exige decisão do usuário.

Aceite: pelo menos o piso e dois pares aprovados visualmente para permitir o protótipo; os demais têm aceite ou motivo de rejeição registrado. Piso aprovado precisa passar por repetição 3×3 sem frestas ou emendas evidentes. Se não houver piso viável, interromper a composição para decidir tratamento.

### PLAZA-ART-03 — Importação e escala

Usar Unity 6000.5.9f1, URP 2D e os pacotes instalados. Derivados serão importados como Sprite, filtro Point, sem compressão e sem mipmaps. Não impor grade 16×16. Determinar PPU com medidas reais da amostra e uma silhueta de referência de personagem na cena de avaliação; registrar a medida escolhida e manter escala coerente nos pares.

Aceite: valores documentados, objetos sem estiramento, bases dos pares alinhadas e comparação BEFORE/AFTER sem deslocamento perceptível do ponto de apoio. Não alterar PlayerMovement, InputActions, câmera de SampleScene ou configurações globais.

### PLAZA-ART-04 — Cena de avaliação separada

Criar `Assets/Scenes/PlazaArtPrototype.unity` pelo Editor ou ferramenta suportada, preservando SampleScene. A cena terá câmera própria e duas pequenas composições lado a lado, identificadas como BEFORE e AFTER, com o mesmo arranjo de objetos e uma referência de escala do personagem. Comparação estática; sem controle de transformação em runtime.

Usar Tilemap somente para o piso aprovado em PLAZA-ART-02; objetos grandes usam SpriteRenderers independentes. Dimensionar a área para observar a amostra, sem assumir já o mapa final de 64×48 tiles. Organização local: Plaza/Grid/Ground e Plaza/Environment/BeforeObjects/AfterObjects. Não criar controladores ou grupos vazios de sistemas ausentes.

Aceite: abrir a cena diretamente, entrar em Play Mode, comparar objetos e piso, conferir ordenação visual, referências e Console; repetir após reabrir a cena. Manter a lista de cenas de build existente.

### PLAZA-ART-05 — Evidências e limites

Registrar candidatos usados/rejeitados, configurações, capturas do Editor e resultado do roteiro de PLAZA-ART-04. Nenhuma declaração de validação visual sem executar o Editor. Versionamento pela equipe exige assets e `.meta` juntos.

## Fora deste recorte

Mapa completo, locomoção na nova cena, colisões jogáveis, interação, Caio, investigação, memória, portão desbloqueável, retorno a cena com estado persistido, animação de água e iluminação dinâmica. Dependem de specs e sistemas posteriores. A presença de água estática na fonte Before será identificada como limitação da arte, sem declarar atendimento à fonte inativa do anexo.

Os valores 64×48 tiles, câmera 7.5 e velocidade de 5 tiles/s continuam referências para a Praça futura. Não serão aplicados ao player ou à câmera compartilhada nesta etapa.

## Dependências e sequência para o plano posterior

1. Aprovar esta spec, incluindo a amostra e os limites.
2. Escrever e revisar o plano de implementação, com arquivos exatos, processo de tratamento e comandos suportados para o Editor.
3. Extrair e revisar a amostra; registrar rejeições antes da composição.
4. Configurar os derivados no Editor e criar a cena separada.
5. Executar o roteiro visual e registrar evidências; manter pendências explícitas.

Esta sequência descreve dependências; não substitui o plano de implementação revisado.

## Registro de aprovação

Após a apresentação desta spec, o usuário respondeu «Vamos implementar» em 2026-10-22. A resposta aprova o escopo apresentado: amostra pequena e protótipo visual estático separado neste checkout. O plano escrito ainda precisa ser revisado conforme o fluxo de skills utilizado; esta aprovação não declara arte, cena ou testes concluídos.

Depois de receber o plano escrito, o usuário informou o Pipeline iniciado na porta 7801 e reiterou «Vamos implementar», autorizando sua execução nativa neste checkout. Resultado em `../plaza-art-prototype-evidence.md`. As árvores foram rejeitadas pelos critérios da própria spec; piso e três pares aceitos satisfazem o mínimo de amostra sem alterar esses critérios.

## Extensão aprovada — tratamento das árvores

Após apresentação da necessidade de reconstruir partes cortadas das copas, o usuário escolheu «Vamos tratar as árvores». A aprovação cobre tratar o par Before/After como derivados separados, preservando as fontes e o protótipo existente. Não adiciona gameplay.

### PLAZA-ART-06 — Árvores tratadas

Completar os contornos cortados, excluir fragmentos vizinhos e produzir duas imagens RGBA isoladas, mantendo a direção artística, o tronco e o canteiro circular. Before conserva a paleta fria e folhas secas; After conserva as flores rosas. Reconstrução por IA deve ser identificada como tal, sem alegar preservação pixel a pixel. Os arquivos originais e os painéis de rejeição anteriores permanecem preservados.

Aceite: par com copas e bases completas, margem transparente, sem fragmentos vizinhos ou franjas perceptíveis em branco/preto/piso; base e escala coerentes na cena. Importação segue PLAZA-ART-03. Adicionar um sprite em cada grupo já existente pelo Editor, sem duplicar objetos nas reexecuções. Repetir os validadores e Play Mode após salvar/reabrir. Registrar prompts, ferramenta, hashes, PPU, pivôs e capturas.

Execução de PLAZA-ART-06 concluída: par tratado integrado e validado no Editor; proveniência, critérios e limitações em ../plaza-tree-treatment.md. A reconstrução por IA não altera o critério de preservar os originais.
