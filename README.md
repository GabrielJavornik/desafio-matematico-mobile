# Desafio Matemático

Versão aprimorada do projeto `MathGame` da aula de 12/08.

## Funcionalidades

- Adição, subtração, multiplicação e divisão, com seleção das operações.
- Dificuldades fácil (1–10), médio (1–50) e difícil (1–100).
- Partidas com 10 questões e barra de progresso.
- Temporizador de 30 segundos por questão, com mudança de cor.
- Validação da resposta para aceitar somente números inteiros.
- Feedback imediato para acertos, erros e tempo esgotado.
- Pontuação por dificuldade e bônus pelo tempo restante.
- Estatísticas finais de pontos, precisão, acertos e tempo médio.
- Classificação de desempenho ao terminar a partida.

## Pontuação

Cada acerto recebe uma pontuação base de 100, 200 ou 300 pontos conforme a
dificuldade. O bônus de velocidade soma 5 pontos por segundo restante,
multiplicado pelo nível de dificuldade.

## Como executar

Abra `MathGame.slnx` no Visual Studio 2026 com a carga de trabalho .NET MAUI
instalada. Selecione um emulador Android ou Windows Machine e execute o projeto.

O projeto foi validado nos alvos `net10.0-android` e
`net10.0-windows10.0.19041.0`.
