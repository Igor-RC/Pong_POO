namespace PongGame
{
    public record EstadoJogo(
        Rectangle Bola,
        Rectangle Raquete1,
        Rectangle Raquete2,
        string Nome1,
        string Nome2,
        int Pontos1,
        int Pontos2,
        SituacaoJogo Situacao,
        string? Vencedor,
        int Batidas);
}

