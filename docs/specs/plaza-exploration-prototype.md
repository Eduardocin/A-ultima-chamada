# PLAZA-EXP — Praça explorável de 64×48 tiles

Status: spec e plano aprovados pelo usuário; implementação e validação automatizada/visual executadas; teste com teclado físico pendente por decisão do usuário.
Fonte: plano «Organização e integração do Tileset da Praça» e continuidade da sessão de arte.

## Intenção e decisões confirmadas

Criar uma Praça onde seja possível caminhar, reconhecer regiões e avaliar caminhos, escala, câmera e obstáculos. O usuário escolheu explicitamente **64×48 tiles**, em vez da alternativa compacta 32×24. Após receber esta spec, respondeu «Pode continuar», aprovando o recorte apresentado.

A cena de comparação `PlazaArtPrototype` continua preservada. A nova cena será `Assets/Scenes/PlazaExplorationPrototype.unity`. Esta entrega é um protótipo de circulação; não conclui o vertical slice narrativo da Praça nem a sprint 1.

## Base verificada neste checkout

- Unity 6000.5.9f1, URP 2D, Input System, Tilemap e Test Framework instalados. Sem necessidade de dependências novas.
- Existem PlayerInputReader, FoundationInputRouter e PlayerMovement, com entrada e física já implementadas. PlayerMovement possui velocidade serializada, padrão de código 3 unidades/s.
- Não há componente de acompanhamento de câmera, interação, Caio, diálogo, MemoryGate ou StateSpriteSwap implementado neste checkout.
- Arte validada: piso e pares de banco, poste, fonte e árvore. As árvores tratadas são derivados de edição por IA com proveniência registrada.
- Piso real: 76×76 pixels, 76 PPU, equivalente a uma célula de 1×1 unidade. O rótulo de referência 16×16 não corresponde aos recortes utilizados.
- SampleScene, PlazaArtPrototype e alterações locais de ProjectSettings devem permanecer preservadas.

## Abordagens consideradas

1. **Recomendada: nova cena explorável com movimento existente e câmera própria.** Valida os 64×48 tiles escolhidos sem misturar o laboratório de arte com gameplay nem depender de sistemas narrativos ausentes.
2. **Transformar a cena de comparação em mapa jogável.** Evita uma cena nova, mas perde a comparação estática e mistura objetivos de validação.
3. **Implementar também interação e memória agora.** Anteciparia várias dependências ainda não aprovadas e dificultaria avaliar circulação isoladamente.

## Requisitos aprovados

### PLAZA-EXP-01 — Dimensão e estado inicial

O mapa terá exatamente 64 colunas × 48 linhas: 3072 células de chão, cada uma com 1×1 unidade Unity. Origem de célula no canto inferior esquerdo (-32,-24); limite exterior do terreno em x[-32,32] e y[-24,24]. Grade sem recortes forçados ou reamostragem dos originais para 16 pixels.

Usar a arte Before como estado inicial único: bancos envelhecidos, postes apagados, árvore seca e fonte Before. A água estática já desenhada nessa fonte continua uma limitação conhecida. Os sprites After permanecem disponíveis no projeto, sem criar uma segunda versão simultânea do mapa ou troca de estado nesta etapa.

Aceite: verificar dimensões e contagem de células pelo Editor, renderização sem frestas e referências válidas após reabrir a cena.

### PLAZA-EXP-02 — Composição e circulação

O layout terá cinco pontos de referência reconhecíveis, nas seguintes posições aproximadas de autoria:

| Região | Centro de referência (unidades Unity) | Elementos desta etapa |
| --- | --- | --- |
| Fonte central | (0,0) | Fonte e bancos, com circulação ao redor |
| Jardim | (-20,10) | Árvores, bancos e postes; sem vegetação nova não validada |
| Comércio | (20,10) | Espaço reservado e indicação visual provisória; fachadas finais pendentes |
| Investigação | (-18,-12) | Banco e ponto reservado; sem pista coletável nem interação |
| Saída | (0,21) | Indicação visual provisória na borda norte; sem troca de cena |

Entrada/spawn do personagem em (0,-18). Todas as regiões deverão ser alcançáveis andando a partir desse ponto, com corredores de pelo menos 2 unidades livres entre obstáculos. Conectar a entrada à fonte e à saída, e fornecer derivações para jardim, comércio e investigação. Indicações provisórias devem comunicar sua função, sem parecer interações funcionais.

Como ainda há apenas um piso validado, a primeira composição pode usar variação de cor por célula para destacar caminhos, sem modificar o PNG original. Não extrair fachadas nem gerar arte adicional implicitamente nesta tarefa. Essa limitação deve constar nas evidências visuais, sem declarar arte final ou densidade final de cenário.

Aceite: percorrer as cinco regiões em Play Mode; nenhuma região inacessível ou passagem aparentemente transitável bloqueada. Revisar enquadramento e legibilidade dos marcos em capturas do mapa e da câmera do jogador.

### PLAZA-EXP-03 — Personagem e entrada

Criar um prefab específico `Assets/Prefabs/Player/PlazaPlayer.prefab`, reutilizando os três componentes existentes e FoundationControls, com referências explícitas. O personagem será uma silhueta provisória legível, de aproximadamente 1 unidade de altura, com ponto de apoio identificável no chão; não requer animações nem arte definitiva.

WASD e setas movem; soltar interrompe o movimento; diagonal não aumenta a velocidade total. Proposta: velocidade de **5 tiles/s = 5 unidades/s** somente no prefab desta cena. A equivalência depende da célula de uma unidade definida em PLAZA-EXP-01. Não alterar o valor padrão no código de PlayerMovement, o asset de controles ou outros prefabs/cenas.

Perder o foco não deve deixar o personagem andando. E/Escape não iniciam interações ou diálogos nesta cena, pois esses destinos ainda não existem.

Aceite: testar teclado real e entrada virtual em Play Mode, movimento axial/diagonal, soltura e perda/retorno de foco; conferir a velocidade configurada e a distância percorrida em uma janela de teste com tolerância física registrada.

### PLAZA-EXP-04 — Colisões e limites físicos

Usar somente Rigidbody2D/Collider2D neste fluxo. O corpo do jogador colide com fonte, bancos e bases/troncos das árvores, além do perímetro exterior do mapa. Postes recebem colisão na base quando estiverem na área de circulação. Copas, flores e glows não ampliam o bloqueio físico.

Colisores serão ajustados à projeção das partes sólidas no chão, não ao retângulo inteiro de cada sprite. Não adicionar física 3D. A saída visual permanece no limite fechado nesta etapa e não comunica um portão desbloqueável já funcional.

Aceite: pressionar o jogador contra faces/cantos de cada tipo de obstáculo e contra os quatro limites do mapa; não atravessar, surgir dentro de sólidos ou ficar preso permanentemente. Percorrer as rotas de PLAZA-EXP-02 sem bloqueios involuntários.

### PLAZA-EXP-05 — Câmera exclusiva do protótipo

Câmera ortográfica própria acompanha o personagem, com referência explícita ao alvo e profundidade fixa. Proposta: **Orthographic Size 7,5** e acompanhamento direto em LateUpdate, sem zoom ou suavização configurável nesta etapa.

Conter a câmera no retângulo do mapa, usando as meias-extensões visíveis calculadas com o aspecto atual. Se a janela mostrar uma área maior que o mapa em algum eixo, centralizar nesse eixo, evitando intervalo de clamp invertido. Não permitir que o limite de câmera impeça o jogador de percorrer a borda transitável.

Este limite é específico de PLAZA-EXP; S01-CAM continua sem limites na cena Foundation prevista. A aprovação desta spec não muda os critérios da fundação nem declara a tarefa S01-02 concluída.

Aceite: caminhar pelos quatro extremos e pelo centro em Play Mode, verificar jogador visível e acompanhamento estável; testar ao menos 16:9 e 4:3. Cobrir cálculo dos limites, profundidade fixa e caso de viewport maior que o mapa em testes automatizados.

### PLAZA-EXP-06 — Ordenação visual e apresentação

Piso fica atrás de personagens e objetos. Ordenar jogador e objetos pela posição dos pés/base no eixo Y: quem estiver mais ao sul aparece à frente, permitindo passar por trás de copas sem desenhar o personagem sempre sobre elas. Empates seguem prioridade estável documentada, sem oscilar entre frames.

Exibir instrução discreta em português para WASD/setas. Identificar regiões e elementos ainda provisórios de forma legível. HUD não deve seguir a movimentação da câmera como um objeto perdido no mundo. A implementação usa recursos existentes; não introduzir telas, menus ou input extra.

Aceite: passar ao sul e ao norte de árvore/banco; a oclusão corresponde ao posicionamento no chão. Verificar texto e enquadramento em 16:9/4:3. Nenhuma instrução oferece interação que não foi implementada.

### PLAZA-EXP-07 — Preservação, testes e evidências

Criar cena, prefab e assets serializados somente pelo Editor/ferramentas suportadas, com `.meta` gerados e GUIDs estáveis. Não substituir SampleScene, PlazaArtPrototype, fontes, sprites aceitos, câmera de outras cenas, scripts existentes de Player ou configurações globais. Não modificar a lista de cenas de build sem decisão adicional.

Executar testes relevantes de câmera/ordenação e regressão do movimento e entrada reutilizados. No Editor: validar referências, Console e integração visual; percorrer as regiões, pressionar obstáculos, testar câmera e repetir o roteiro após reabrir a cena. Registrar versão, estado de trabalho testado, capturas, resultados e limitações por requisito. Não concluir itens de backlog de interação/diálogo/memória com base nesta entrega.

Aceite: critérios desta spec com evidência, sem referências quebradas ou regressões conhecidas introduzidas. Versionamento e integração pela equipe continuam necessários para entrega compartilhada.

## Separação de responsabilidades proposta

Entrada e movimento permanecem nos componentes existentes. Um componente de câmera exclusivo mantém acompanhamento e limites; a ordenação visual tem responsabilidade separada do movimento. A autoria da cena organiza Grid/Ground/Paths, Environment, Player e UI, sem GameManager global e sem grupos de sistemas ainda ausentes. Novas referências de cena/prefab são explícitas.

Dependência com Gameplay registrada: montagem de prefab reutiliza Player, e velocidade local, câmera e colisões precisam ser aceitas por esta spec. Nenhum ajuste é aplicado aos sistemas compartilhados como consequência do módulo Mundo.

## Fora desta etapa

Interação, pistas, inventário, NPCs, diálogos, recuperação de memórias, transformação Before/After em runtime, desbloqueio de portão, troca de áreas, salvamento, animação de água, áudio final e arte final de personagem/comércio. Não criar substitutos paralelos para sistemas ausentes.

## Gate e próximos passos

A dimensão 64×48 foi escolhida pelo usuário. A resposta «Pode continuar», após a apresentação deste arquivo e do resumo de comportamento, aprova também velocidade local 5 unidades/s, câmera 7,5 com contenção, colisões, estado Before único e apresentação provisória. As expressões «Proposta» nos requisitos registram a formulação apresentada e aprovada.

Plano de implementação aprovado pela resposta «Aprovado». A execução ocorre neste checkout, preservando a cena de arte e os sistemas compartilhados. Resultados e limitações serão registrados em `../plaza-exploration-evidence.md`.
