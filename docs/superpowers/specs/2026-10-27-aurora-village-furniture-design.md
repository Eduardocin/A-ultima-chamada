# Mobiliário restaurado da vila

2026-10-27. Status: **aprovada pelo usuário: «Sim aceito»**, após a comparação e proposta de integração dos 11 bancos e 34 muretas. Executar nesta sessão pelo fluxo inline já utilizado, sem nova pausa do plano. Ambas as artes After apresentadas foram aceitas.

## Problema verificado

O usuário observou que bancos e muretas ficam abaixo da referência artística e permanecem em Before no After. Auditoria somente leitura da V2 aberta: **11 bancos e 34 segmentos de mureta**, todos sem ligação à apresentação Village. Os bancos têm um par After antigo, mas o manifesto de troca contempla somente fonte/árvores. As muretas não têm par After. A cena estava limpa, em Before, fora de Play Mode. Evidência: `docs/evidence/village-furniture/audit.json`.

## Abordagens

1. Ligar o banco After existente e manter as muretas: menor alteração, mas conserva a diferença de qualidade observada e deixa as muretas sem transformação.
2. **Recomendada:** conservar o Before atual e produzir novos After para banco e mureta, coerentes com a vila da referência. Reutilizar o controlador local existente e manter posições, escala, apoio e física. Usar a autorização PixelLab para duas amostras iniciais; rejeitar resultados ruins antes de integrar.

Não redesenhar canteiros ou aumentar/realocar mobiliário nesta correção. Os dois gradis da saída não são muretas e permanecem fora deste recorte.

## Requisitos e aceite

- **MOB-01 — Transformação:** todos os 11 bancos e 34 segmentos atuais recebem pares explícitos no componente `VillageDecorPresentation`. Before conserva os sprites existentes; After usa os novos pares revisados. Fonte Before/After continua sendo a referência local. Reversão e desativação não deixam peças restauradas indevidas. Não criar outro sistema de estado.
- **MOB-02 — Qualidade:** banco restaurado com madeira quente, ferragens elegantes e apoio legível; mureta baixa de alvenaria clara, blocos e capeamento bem definidos. Sem lixo, manchas de recorte, chão pintado, vizinhos ou brilho artificial. Perspectiva, escala e material devem combinar com a praça. Comparar a arte antiga, as amostras e uma captura na escala de jogo; a inclusão definitiva exige aceite visual.
- **MOB-03 — Preservação:** manter posições atuais do usuário, rota, Collider2D, materiais, profundidade, Player/câmera/HUD, água e vegetação. Preservar PNGs/metas antigos; novos After em pasta própria, pivô e largura compatíveis com Before, sem deformação. Proteger qualquer nova edição do Editor antes de integrar. Não restaurar baselines antigos.
- **MOB-04 — Orçamento:** duas amostras iniciais com `edit_image_pixen`, uma geração cada, dentro das até 20 para objetos. A floreira já consumiu uma. Nenhuma geração da reserva de 20 para personagem; nenhuma despesa paga. Contabilizar jobs pendentes antes de enviar e nunca repetir automaticamente uma submissão incerta.
- **MOB-05 — Validação:** testes na cena salva V2 para troca de todos os bancos/muretas e reversão sem mudança física; comparação visual no próprio Editor. Somente testes novos e regressões pertinentes que carreguem V2. Não carregar mapas antigos, não executar suíte integral. Salvar em Before; registrar o percurso da etapa anterior ainda falhando sem atribuir a correção a esta etapa. Sem commit/push/merge.

## Limites e aprovação

O pedido atual define a necessidade da transformação e a referência de qualidade. Esta extensão da spec anterior, que preservava o mobiliário antigo, foi aprovada junto das amostras. Aprovação das peças não substitui verificar seus apoios e a troca real na cena.

## Amostras prontas para decisão

Banco e mureta gerados e inspecionados pelo agente. Comparação: `docs/evidence/village-furniture/furniture-comparison.png`. Débito acumulado3 (floreira + banco + mureta), saldo37, sendo17 ainda para objetos e20 reservadas ao personagem. Nenhuma amostra foi importada em Assets ou aplicada à cena. Pivôs/apoio serão conferidos no Editor antes da inclusão definitiva.
