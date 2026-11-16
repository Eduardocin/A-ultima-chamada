# ADR-003 — Composição artística da praça

- Data: 2026-10-22.
- Status: aceita pela aprovação da spec PLAZA-DRESS («Vamos continuar») e do plano («Sim»).
- Requisitos: PLAZA-DRESS-01 a 06.

## Contexto

O protótipo explorável de 64×48 já permite circulação, mas ainda usa poucos elementos das pranchas fornecidas. O usuário solicitou continuar a integração das imagens.

## Escolha

Extrair derivados Before das fontes preservadas e compor as cinco regiões na cena existente, exclusivamente sob Environment/Dressing. Reutilizar SpriteRenderer, WorldDepthOrder e footprints estáticos 2D. Catálogo e auxiliares ficam separados dos anteriores; a cena salva não depende deles em execução.

## Alternativas consideradas

Criar outra cena duplicaria o mapa já validado. Redesenhar peças por IA ampliaria o escopo e a proveniência. Usar recortes com fragmentos vizinhos violaria o aceite visual. Foram escolhidas peças limpas alternativas das próprias pranchas para a segunda fachada e o muro; candidatos complementares ruins foram rejeitados.

## Consequências

Onze sprites novos suportam 71 instâncias nas cinco regiões. Preservam-se os objetos, rotas, controles e câmera anteriores. Fachadas e portão são cenário estático; interação, memória, transição e acabamento final permanecem fora desta etapa. Teste humano do teclado e versionamento pela equipe continuam pendentes.

Implementação, verificações e limites: [evidências](../plaza-dressing-evidence.md).
