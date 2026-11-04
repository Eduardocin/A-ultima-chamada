# ADR-009 — Bancos e muretas no After da V2

Data: 2026-10-27. Status: aceita pelo usuário «Sim aceito», junto da comparação de arte e spec MOB.

## Contexto

O After deixava 11 bancos e 34 muretas com a arte Before. O banco After antigo não estava ligado; muretas não tinham par. O usuário rejeitou a qualidade frente à referência de vila e aprovou as duas novas amostras PixelLab.

## Decisão

Manter o Before existente e ligar os dois novos After ao `VillageDecorPresentation`, preservando os pares já integrados. Continuar seguindo a apresentação da fonte; não criar estado global. Arte nova em pasta própria, sem editar fontes/metas antigas. Ajustar importação para largura e linha de apoio compatíveis, sem mudar Transforms, colisores, materiais ou rotas.

## Alternativas e consequências

Somente ativar o banco After antigo não atenderia à revisão visual nem às muretas. Reconstruir mobiliário/layout inteiro ampliaria o escopo e alteraria a autoria. Foram usadas duas gerações nesta extensão; total3/20 para objetos, saldo37, reserva20 personagem. Não são necessárias novas gerações.

Requisitos MOB-01 a MOB-05. A execução depende de verificar a cena salva e os apoios no Editor; aprovação de arte não substitui essa validação. Evidências em `docs/evidence/village-furniture`.
