# ♟️ Xadrez Console em C#

[![build-e-testes](https://github.com/AdryannSilvaa/xadrez_console/actions/workflows/dotnet.yml/badge.svg)](https://github.com/AdryannSilvaa/xadrez_console/actions/workflows/dotnet.yml)

Jogo de xadrez completo para dois jogadores, rodando no terminal, desenvolvido em **C# (.NET 8)** com foco em **Programação Orientada a Objetos**.

## ✨ Funcionalidades

- Tabuleiro desenhado no console, com destaque das casas para onde a peça selecionada pode se mover
- Movimentos de todas as peças: Rei, Dama, Torre, Bispo, Cavalo e Peão
- Jogadas especiais: **roque**, **en passant** e **promoção** de peão
- Detecção de **xeque**, **xeque-mate** e **empate por afogamento**
- Validação de jogadas inválidas com exceções próprias (`TabuleiroException`)
- Lista de peças capturadas por cada jogador

## 🧱 Estrutura do projeto

```
xadrez-console/
├── xadrez-console/
│   ├── tabuleiro/   # Camada genérica: Tabuleiro, Posicao, Peca, Cor, TabuleiroException
│   ├── xadrez/      # Regras do xadrez: PartidaDeXadrez e uma classe para cada peça
│   ├── Tela.cs      # Desenha o tabuleiro e lê/valida as jogadas
│   └── Program.cs   # Ponto de entrada e laço principal da partida
└── xadrez-console.Tests/  # Testes automatizados (xUnit)
```

A separação entre a camada **tabuleiro** (genérica) e a camada **xadrez** (regras do jogo) mostra conceitos de POO como **herança** (cada peça herda de `Peca`), **polimorfismo** (`movimentosPossiveis()` implementado por cada peça), **encapsulamento** e **tratamento de exceções**.

## ▶️ Como executar

```bash
git clone https://github.com/AdryannSilvaa/xadrez_console.git
cd xadrez_console/xadrez-console/xadrez-console
dotnet run
```

Ou abra `xadrez-console/xadrez-console.sln` no **Visual Studio** e pressione **F5**. Informe a origem e o destino no formato coluna + linha (ex.: `e2` → `e4`).

## 🧪 Testes

```bash
dotnet test xadrez-console/xadrez-console.Tests
```

Os testes cobrem movimentos de peão, xeque-mate, en passant, roque, roque proibido por casa atacada, entradas inválidas e afogamento (empate de Sam Loyd em 10 lances). Eles rodam no GitHub Actions a cada push.

## 🛠️ Correções feitas

- **Entrada inválida derrubava o jogo:** digitar só uma letra, deixar vazio ou informar uma casa fora do tabuleiro (ex.: `z9`) gerava `IndexOutOfRangeException`/`FormatException`. Agora a entrada é validada e aceita letras maiúsculas.
- **Afogamento travava a partida:** quando o jogador da vez não tinha jogadas legais sem estar em xeque, o jogo ficava preso. Agora é declarado **empate**.
- **Roque atravessando casa atacada:** era permitido. Agora o rei não pode passar por uma casa sob ataque.
- **En passant no teste de xeque-mate:** a peça vulnerável era atualizada só depois do teste de mate, então uma defesa por en passant era ignorada.
- Projeto migrado de .NET Framework 4.5.2 para **.NET 8**, `bin/` e `obj/` removidos do repositório e `.gitignore` adicionado.

## 🛠️ Tecnologias

![C#](https://img.shields.io/badge/C%23-239120?style=flat&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET_8-512BD4?style=flat&logo=dotnet&logoColor=white)
![xUnit](https://img.shields.io/badge/xUnit-testes-5E2750?style=flat)
![GitHub Actions](https://img.shields.io/badge/GitHub_Actions-CI-2088FF?style=flat&logo=githubactions&logoColor=white)
