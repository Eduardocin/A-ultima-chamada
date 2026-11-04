# Praça — alinhamento da narrativa e assets do fluxo Amizade

**Status:** aprovado pelo usuário em 2026-11-01: seguir os documentos da Sprint 2, com três pistas contando a carta; na V2, preservar o portão norte e adaptar a fala, conforme correção do usuário.

## Objetivo

Alinhar o fluxo jogável da Praça à narrativa aprovada: Carta rasgada + Bilhete no banco + Fotografia da fonte → conversa com Caio → memória Amizade recuperada. A memória transforma a Praça e libera o portão norte na V2. Caio recebe uma animação idle curta e legível, sem reutilizar a caminhada rejeitada.

## Escopo e limites

- Atualizar as cenas de Praça que usam `Memory_friendship`, para que a carta descubra Amizade e também conte como a pista `fragment`; banco e fotografia continuam como `note` e `photo`.
- Exigir as três pistas e usar os diálogos/descrições corretos da Sprint 2; evitar revelar Caio antes da conversa com ele.
- A V2 termina no portão norte. Dona Marta permanece na Cafeteria, conforme a narrativa. Telhados e demais cenários não mudam.
- Gerar um idle de quatro quadros para Caio a partir de sua arte atual, mantendo a silhueta e a paleta; aumentar a leitura visual sem escalar o collider.
- Esta entrega cobre o caminho principal da Praça. Os moradores do PR narrativo #6 e as áreas Cafeteria/Torre ficam para a integração/etapa correspondente.
- Não adicionar ou executar bateria automatizada; validar compilação, referências e visual dos assets/cena modificados no Editor.

## Abordagem escolhida

O `MemoryPickup` existente ganha configuração opcional de `ClueData` e `ClueManager`. Nas cenas de Praça, a carta continua sendo um único alvo interativo: coleta Amizade e registra `fragment`. Instâncias sem essa configuração preservam o fluxo antigo.

Para Caio, usar uma folha idle nova, com quatro quadros alinhados e sutis, em um componente pequeno que alterna os sprites. A arte não move a raiz nem o colisor. Isso evita reutilizar frames de caminhada e dispensa um Animator Controller sem necessidade.

A integração do idle inclui o prefab narrativo `CaioNarrative`, herdado pela instância da V2. Aceite dirigido: em Play Mode, o único animador de Caio deve exibir os quatro sprites enquanto os frames do jogo avançam; a verificação não exige percorrer o mapa.

## Alternativas consideradas

- Adicionar `ClueObject` à carta: dois componentes `IInteractable` no mesmo alvo poderiam competir pela interação; descartada.
- Reaproveitar frames de caminhada como idle: contrariaria o feedback sobre a animação atual; descartada.
- Criar um sistema genérico de animação para NPCs: ampliaria a mudança sem atender melhor ao idle único de Caio; adiado.

## Conteúdo aprovado

- Pistas obrigatórias: `fragment` / Carta rasgada, `note` / Bilhete no banco, `photo` / Fotografia da fonte.
- O texto da foto mostra dois rapazes e não identifica Caio antes da conversa.
- A fala pronta de Caio da V2 direciona ao portão norte e à Dona Marta na Cafeteria.
- Recuperar a memória continua sendo o gatilho da transformação e do desbloqueio.
