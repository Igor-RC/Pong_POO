using System.Media;

namespace PongGame
{
    // responsável por carregar e tocar os efeitos sonoros
    public class GerenciadorSom
    {
        private readonly SoundPlayer _batida = Carregar("batida.wav");
        private readonly SoundPlayer _ponto = Carregar("ponto.wav");
        private readonly SoundPlayer _vitoria = Carregar("vitoria.wav");
        private EstadoJogo? _anterior;

        // compara o estado atual com o anterior para saber o que aconteceu
        public void Processar(EstadoJogo atual)
        {
            if (_anterior != null)
            {
                bool marcouPonto = atual.Pontos1 > _anterior.Pontos1 ||
                                   atual.Pontos2 > _anterior.Pontos2;

                if (marcouPonto && atual.Situacao == SituacaoJogo.Encerrado)
                    _vitoria.Play();
                else if (marcouPonto)
                    _ponto.Play();
                else if (atual.Batidas > _anterior.Batidas)
                    _batida.Play();
            }

            _anterior = atual;
        }

        private static SoundPlayer Carregar(string arquivo)
        {
            var som = new SoundPlayer(
                Path.Combine(AppContext.BaseDirectory, "Sons", arquivo));
            som.Load();
            return som;
        }
    }
}

