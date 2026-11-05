# Bordas ornamentais dos caminhos centrais

2026-10-27. Aprovado para execução nesta sessão pelo usuário: barreiras físicas com aberturas; depois corrigiu «não é para fechar tudo vale mais para os caminhos centrais» e autorizou «vamos terminar a task». Essa orientação substitui a proposta anterior de contornar todos os caminhos e de ampliar acessos. Sem nova pausa de planejamento.

## Direção

Ornamentar as laterais dos quatro braços centrais que chegam à fonte, seguindo o piso claro real da `PlazaTerrainV2Prototype`. Usar pequenos trechos alternados de muretas/floreiras, plantas em camadas e vasos com flores. O usuário quer orientação e preenchimento; jardins, comércio, recantos e periferia continuam abertos. Não criar cerca contínua, labirinto ou muro ao redor da praça.

Abordagens consideradas: somente borda visual (usuário escolheu física); contornar todos os caminhos (usuário rejeitou); **trechos físicos nos eixos centrais com aberturas amplas** (direção final). Reutilizar artes aprovadas, sem novas gerações. Nos trechos verticais usar floreiras em grupos; não girar a arte frontal de mureta em90°. Nos horizontais, muretas baixas com plantio/recipientes coerentes sobre o pavimento.

## Critérios

- **CENT-01:** conjuntos ornamentais visíveis nos braços norte, sul, leste e oeste. Esquema em `docs/evidence/village-route-borders/route-border-proposal.png` marca16zonas/40unidades de borda; é distribuição inicial, não obrigação de ocupar pontos conflitantes. Sem contornar caminhos periféricos ou fechar o pátio da fonte.
- **CENT-02:** somente bases de muretas e floreiras recebem Collider2D físico. Vegetação/apoios baixos são decoração. Manter aberturas amplas entre conjuntos e nas junções; nenhuma nova base invade qualquer célula atual de caminho/pátio/anel, caixas livres2×2 já registradas ou obstáculo existente. Não usar colisores invisíveis para unir peças separadas. Novos sólidos devem bloquear contato e permitir afastamento; profundidade por apoio.
- **CENT-03:** piso, cores, células, fonte, árvores, prédios, bancos, controles, câmera, água, luzes e objetos atuais preservados. **Zero novos conectores de piso**. Posições editadas pelo usuário não mudam. Backup da entrada pelo Editor antes de integração; alterações históricas não são restauradas.
- **CENT-04:** todos os novos sprites têm pares Before/After no controlador local existente: Before seco/envelhecido, After florido/restaurado. Mesmas posições/colisões; preservar153ligações já existentes. Usar floreira, arbusto, apoio de pedra e mureta aprovados; arte original/metas intactos. Zero gerações adicionais; saldo37/reserva20 personagem.
- **CENT-05:** testes somente na V2: troca/reversão, todos os novos sólidos fora do piso caminhável, aberturas e caixas2×2, colisão/profundidade e preservação. Capturas reais centrais Before/After e visão geral. Registrar limites sem alegar que o percurso histórico já bloqueado foi corrigido. Cena final salva limpa emBefore, fora dePlay. Sem commit/push/merge ou regressão em mapas antigos.
