# Amostra de vida na Praça — 2026-10-30

**Status:** aprovada na conversa. O usuário respondeu «Vamos fazer» à proposta de uma árvore animada, poucas pétalas e Elias visualmente 35% maior. A aprovação é desta amostra, sem expansão para todas as árvores.

- **VIDA-01 — Árvore:** usar a árvore isolada no jardim novo, `Plaza/Environment/VillageDressing/FloralBorders/BedTree60` (26.06, -1.05). Vento lento e discreto na copa; tronco inferior, apoio, Transform, colisão e profundidade preservados. Before com vento mais fraco; After com vento suave mais perceptível. Sem girar a árvore inteira.
- **VIDA-02 — Pétalas:** poucas pétalas rosadas ocasionais ao redor dessa árvore somente no After. Em Before, desativação do componente ou referências inválidas, parar emissão e limpar partículas. Não cobrir pistas/UI nem acrescentar colisão. Sem novas plantas ou áudio.
- **VIDA-03 — Elias:** ampliar o visual para 1,35×, em idle e nos 16 quadros de caminhada. Preservar os pés como apoio, o desenho e o ciclo atuais, root Transform, Rigidbody2D, collider e velocidade. Não modificar os PNGs aceitos ou o prefab compartilhado. Câmera permanece em orthographic size 7,5.
- **VIDA-04 — Integração:** manter painel Before/After e memória funcionando. Material e efeito são locais à árvore da amostra; sem configurações globais, pacotes, outras cenas ou expansão automática. Cena final salva fora do Play na prévia encontrada.

## Escolhas técnicas do implementador

Um shader local derivado do Sprite-Lit da versão URP instalada desloca a amostragem da copa, com influência zero abaixo de 43% da altura do sprite. Deslocamento máximo aproximado de 0,045 unidade no After e metade no Before; o material conserva a iluminação 2D existente. Componente com referências explícitas detecta o sprite Before/After e controla vento e partículas. As pétalas usam ParticleSystem existente no Unity, com menos de uma emissão por segundo e limite baixo de partículas.

Para Elias, criar sprites nativos derivados que reutilizam as texturas atuais, os mesmos recortes e pivôs e PPU dividido por 1,35. Trocar apenas as referências da instância da V2. Isso aumenta a apresentação sem escalar o objeto que carrega a física ou reescrever o animador.

## Validação reduzida

Uma observação consolidada em Play: tamanho visual 1,35×, pés/collider/câmera e animação preservados; vento variando na copa com região inferior fixa; Before sem pétalas, After com poucas pétalas e retorno ao Before limpando o efeito; desativação restaura repouso. Conferir compilação, referências e Console, capturar amostra curta. Sem nova suíte ampla ou testes por etapa, conforme preferência expressa do usuário. Aceite estético depende da avaliação da amostra pelo usuário.
