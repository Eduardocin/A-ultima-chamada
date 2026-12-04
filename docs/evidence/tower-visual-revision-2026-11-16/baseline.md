# Baseline da revisão visual da Torre

Data de início: 2026-11-16. Unity 6000.5.9f1; branch codex/torre; HEAD 788eef9977c715fbf2128da76e3174839c4d0bb3.

- Cena aberta em Edit Mode, com alterações não salvas, quando a execução foi retomada. Snapshot de 100 objetos em `baseline-layout.json`.
- Cópia da cena salva e cópia da cena aberta preservadas em `.superpowers/tower-visual-revision/`, fora dos assets e sem versionar. A diferença observada entre ambas foi a posição Y da plataforma: -1,75 na versão salva e -1,58 na aberta.
- Stage inicialmente vazio. Status e hashes SHA-256 de todos os assets fonte da Torre guardados no mesmo diretório de backup. Alterações anteriores e arquivos não rastreados não pertencem automaticamente a esta revisão.
- Pistas atuais: clue_tower_parchment, clue_tower_hourglass_quill, clue_tower_framed_photos. Preservar esses IDs durante o ajuste visual.
- A primeira chamada de snapshot excedeu o tempo de resposta do Pipeline, mas concluiu; o JSON e a cópia da cena aberta foram verificados em disco.
- Após uma interrupção da sessão, o Editor estava fechado; o projeto foi reaberto pelo Unity CLI. Nenhuma geração anterior foi repetida para recuperar arquivos: os quadros existentes foram baixados da galeria.

Capturas, testes e aceite da montagem revisada serão registrados separadamente. Este baseline não declara o funcionamento da revisão.
