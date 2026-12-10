# ♟️ Xadrez Console em C#

Jogo de xadrez completo para dois jogadores, rodando no terminal, desenvolvido em **C# (.NET Framework)** com foco em **Programação Orientada a Objetos**.

## ✨ Funcionalidades

- Tabuleiro desenhado no console, com destaque das casas para onde a peça selecionada pode se mover
- Movimentos de todas as peças: Rei, Dama, Torre, Bispo, Cavalo e Peão
- Jogadas especiais: **roque**, **en passant** e **promoção** de peão
- Detecção de **xeque** e **xeque-mate**
- Validação de jogadas inválidas com exceções próprias (`TabuleiroException`)
- Lista de peças capturadas por cada jogador

## 🧱 Estrutura do projeto

```
xadrez-console/
├── tabuleiro/   # Camada genérica: Tabuleiro, Posicao, Peca, Cor, TabuleiroException
├── xadrez/      # Regras do xadrez: PartidaDeXadrez e uma classe para cada peça
├── Tela.cs      # Responsável por desenhar o tabuleiro e ler as jogadas
└── Program.cs   # Ponto de entrada e laço principal da partida
```

A separação entre a camada **tabuleiro** (genérica) e a camada **xadrez** (regras do jogo) mostra conceitos de POO como **herança** (cada peça herda de `Peca`), **polimorfismo** (`movimentosPossiveis()` implementado por cada peça), **encapsulamento** e **tratamento de exceções**.

## ▶️ Como executar

1. Clone o repositório:
   ```bash
   git clone https://github.com/AdryannSilvaa/xadrez_console.git
   ```
2. Abra `xadrez-console/xadrez-console.sln` no **Visual Studio**
3. Execute com **F5**
4. Informe a posição de origem e de destino (ex.: `e2` → `e4`)

## 🛠️ Tecnologias

![C#](https://img.shields.io/badge/C%23-239120?style=flat&logo=csharp&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET_Framework-512BD4?style=flat&logo=dotnet&logoColor=white)
![Visual Studio](https://img.shields.io/badge/Visual_Studio-5C2D91?style=flat&logo=visualstudio&logoColor=white)
