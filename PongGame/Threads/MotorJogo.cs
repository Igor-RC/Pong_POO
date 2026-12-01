using System.Diagnostics;
using System.Runtime.InteropServices;

namespace PongGame
{
    // executa o jogo em uma thread separada da interface grafica
    public class MotorJogo
    {
        private const int IntervaloMs = 16; 

        private readonly Jogo _jogo;

        // garante que apenas uma thread por vez acesse o jogo e os comandos
        private readonly object _trava = new object();

        // sinalizado: a thread executa
        // não sinalizado: a thread fica bloqueada
        private readonly ManualResetEventSlim _executar = new ManualResetEventSlim(false);

        // sinalizado quando a thread deve terminar
        private readonly ManualResetEventSlim _encerrar = new ManualResetEventSlim(false);

        private Thread? _thread;
        private Comandos _comandos;
        private bool _encerrado;

        public event Action<EstadoJogo>? EstadoAtualizado;

        public MotorJogo(Jogo jogo)
        {
            _jogo = jogo;
        }

        public void Iniciar()
        {
            if (_thread == null)
            {
                _thread = new Thread(Executar)
                {
                    Name = "ThreadDoJogo",
                    IsBackground = true
                };
                _thread.Start();
            }

            AlterarJogo(_jogo.Iniciar);
        }

        public void Pausar() => AlterarJogo(_jogo.Pausar);

        public void Retomar() => AlterarJogo(_jogo.Retomar);

        public void Reiniciar() => AlterarJogo(_jogo.Reiniciar);

        public void DefinirComandos(Comandos comandos)
        {
            lock (_trava)
            {
                _comandos = comandos;
            }
        }

        public void PublicarEstado()
        {
            lock (_trava)
            {
                EstadoAtualizado?.Invoke(_jogo.ObterEstado());
            }
        }

        // encerra a thread e espera ela terminar
        public void Encerrar()
        {
            if (_encerrado) return;
            _encerrado = true;

            lock (_trava)
            {
                _encerrar.Set();
                _executar.Set(); // acorda a thread caso esteja pausada
            }

            _thread?.Join();
            _executar.Dispose();
            _encerrar.Dispose();
        }

        private void AlterarJogo(Action acao)
        {
            lock (_trava)
            {
                acao();

                if (_jogo.Situacao == SituacaoJogo.EmAndamento)
                    _executar.Set();
                else
                    _executar.Reset();

                EstadoAtualizado?.Invoke(_jogo.ObterEstado());
            }
        }

        // metodo executado pela thread do jogo
        private void Executar()
        {
            timeBeginPeriod(1);

            var cronometro = new Stopwatch();

            while (true)
            {
                _executar.Wait(); // bloqueia aqui enquanto o jogo não esta em andamento
                cronometro.Restart();

                lock (_trava)
                {
                    if (_encerrar.IsSet) break;

                    _jogo.Atualizar(_comandos);

                    if (_jogo.Situacao != SituacaoJogo.EmAndamento)
                        _executar.Reset();

                    EstadoAtualizado?.Invoke(_jogo.ObterEstado());
                }

                int espera = IntervaloMs - (int)cronometro.ElapsedMilliseconds;

                if (espera > 0 && _encerrar.Wait(espera)) break;
            }

            timeEndPeriod(1);
        }

        [DllImport("winmm.dll")]
        private static extern uint timeBeginPeriod(uint periodo);

        [DllImport("winmm.dll")]
        private static extern uint timeEndPeriod(uint periodo);
    }
}
