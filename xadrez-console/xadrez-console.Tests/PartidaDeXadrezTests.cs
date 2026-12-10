using tabuleiro;
using xadrez;
using xadrez_console;
using Xunit;

namespace xadrez_console.Tests;

public class PartidaDeXadrezTests
{
    private static Posicao Pos(string s) => Tela.converterPosicao(s).toPosicao();

    private static void Jogar(PartidaDeXadrez partida, string origem, string destino)
    {
        Posicao o = Pos(origem);
        Posicao d = Pos(destino);
        partida.validarPosicaoDeOrigem(o);
        partida.validarPosicaoDeDestino(o, d);
        partida.realizaJogada(o, d);
    }

    [Fact]
    public void Peao_na_posicao_inicial_pode_andar_uma_ou_duas_casas()
    {
        var partida = new PartidaDeXadrez();
        bool[,] mat = partida.tab.peca(Pos("e2")).movimentosPossiveis();

        Assert.True(mat[Pos("e3").linha, Pos("e3").coluna]);
        Assert.True(mat[Pos("e4").linha, Pos("e4").coluna]);
        Assert.False(mat[Pos("e5").linha, Pos("e5").coluna]);
    }

    [Fact]
    public void Mate_do_pastor_invertido_termina_a_partida_com_vitoria_das_pretas()
    {
        var partida = new PartidaDeXadrez();
        Jogar(partida, "f2", "f3");
        Jogar(partida, "e7", "e5");
        Jogar(partida, "g2", "g4");
        Jogar(partida, "d8", "h4");

        Assert.True(partida.terminada);
        Assert.False(partida.empate);
        Assert.Equal(Cor.Preta, partida.jogadorAtual);
    }

    [Fact]
    public void Nao_permite_mover_peca_do_adversario()
    {
        var partida = new PartidaDeXadrez();
        Assert.Throws<TabuleiroException>(() => partida.validarPosicaoDeOrigem(Pos("e7")));
    }

    [Theory]
    [InlineData("")]
    [InlineData("e")]
    [InlineData("z9")]
    [InlineData("e22")]
    public void Entrada_invalida_gera_TabuleiroException_e_nao_derruba_o_jogo(string entrada)
    {
        Assert.Throws<TabuleiroException>(() => Tela.converterPosicao(entrada));
    }

    [Fact]
    public void En_passant_captura_o_peao_adversario()
    {
        var partida = new PartidaDeXadrez();
        Jogar(partida, "e2", "e4");
        Jogar(partida, "a7", "a6");
        Jogar(partida, "e4", "e5");
        Jogar(partida, "d7", "d5");
        Jogar(partida, "e5", "d6");

        Assert.Null(partida.tab.peca(Pos("d5")));
        Assert.IsType<Peao>(partida.tab.peca(Pos("d6")));
        Assert.Single(partida.pecasCapturadas(Cor.Preta));
    }

    [Fact]
    public void Roque_pequeno_move_rei_e_torre()
    {
        var partida = new PartidaDeXadrez();
        Jogar(partida, "e2", "e4");
        Jogar(partida, "e7", "e5");
        Jogar(partida, "g1", "f3");
        Jogar(partida, "b8", "c6");
        Jogar(partida, "f1", "c4");
        Jogar(partida, "g8", "f6");
        Jogar(partida, "e1", "g1");

        Assert.IsType<Rei>(partida.tab.peca(Pos("g1")));
        Assert.IsType<Torre>(partida.tab.peca(Pos("f1")));
    }

    [Fact]
    public void Roque_atravessando_casa_atacada_e_proibido()
    {
        var partida = new PartidaDeXadrez();
        Jogar(partida, "e2", "e4");
        Jogar(partida, "b7", "b6");
        Jogar(partida, "g1", "f3");
        Jogar(partida, "c8", "a6"); // bispo preto passa a atacar f1
        Jogar(partida, "g2", "g3");
        Jogar(partida, "a7", "a5");
        Jogar(partida, "f1", "g2");
        Jogar(partida, "a5", "a4");

        Assert.Throws<TabuleiroException>(() => Jogar(partida, "e1", "g1"));
        Assert.IsType<Rei>(partida.tab.peca(Pos("e1")));
    }

    [Fact]
    public void Afogamento_termina_a_partida_empatada()
    {
        // Afogamento mais rápido conhecido (Sam Loyd, 10 lances)
        var partida = new PartidaDeXadrez();
        string[] lances =
        {
            "e2 e3", "a7 a5",
            "d1 h5", "a8 a6",
            "h5 a5", "h7 h5",
            "h2 h4", "a6 h6",
            "a5 c7", "f7 f6",
            "c7 d7", "e8 f7",
            "d7 b7", "d8 d3",
            "b7 b8", "d3 h7",
            "b8 c8", "f7 g6",
            "c8 e6",
        };
        foreach (string lance in lances)
        {
            string[] p = lance.Split(' ');
            Jogar(partida, p[0], p[1]);
        }

        Assert.True(partida.terminada);
        Assert.True(partida.empate);
    }
}
