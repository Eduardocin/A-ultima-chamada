# Correções dirigidas de Praça, Cafeteria e Torre

Status: comportamento solicitado pela usuária em 2026-12-02; os objetos da Cafeteria serão identificados por inspeção da cena ou captura.

## PRA-OBJ — Próximo destino após Música

Na Praça, antes de recuperar Amizade, o banner segue o fluxo atual. Depois de Amizade e antes de Música, indica o portão norte para a Cafeteria. Depois de recuperar Música na Cafeteria e voltar à Praça, indica "Atravesse o portão ao sul, rumo à Torre.". A Torre só é acessível após Música, conforme S06-ENTRY. Aceite: Play Mode com estado transportado e recarga da Praça mostra o texto correto em cada etapa, sem regressão do diálogo/HUD.

## PRA-GATE — Bloqueio da saída norte

O jogador não deve alcançar a área atrás do portão norte enquanto Amizade não foi apresentada. A barreira física lateral deve se juntar às cercas e ao limite norte sem bloquear o vão central quando o portão abre. Aceite: em Play Mode, tentar contornar por ambos os lados não atravessa a linha do portão fechado; depois da memória, o vão central continua transitável para a Cafeteria. Preservar os elementos e alterações locais existentes.

## CAF-ALPHA — Pixels brancos acidentais

Corrigir somente pixels de fundo branco indevido nos sprites da Cafeteria identificados na inspeção, nos pares Before e After. Preservar a arte, dimensões, pivôs, alinhamento e GUIDs; branco intencional dentro da arte permanece. Aceite: inspeção dos PNGs corrigidos e comparação na cena em ambos os estados.

## TOW-CASE — Caixote de projetos

A colisão física do StarryScrollCase deve acompanhar a base ocupada pelo caixote e pelo livro aberto sem bloquear o corredor à frente nem impedir interações. Aceite: percorrer os lados e tentar atravessar a base em Play Mode, nos dois estados.

## TOW-ALPHA — Globo e mesa

Remover apenas os pixels de fundo branco indevido no ArmillarySphere e na região da ampulheta do CartographyTable, em Before e After, preservando desenho, dimensões, pivôs e GUIDs. Aceite: verificar PNGs e renderização na cena em ambos os estados.

## Entrega

Commits separados: Praça (PRA-OBJ e PRA-GATE), Cafeteria (CAF-ALPHA) e Torre (TOW-CASE e TOW-ALPHA). Não incluir alterações locais preexistentes fora desses requisitos; sem push.
