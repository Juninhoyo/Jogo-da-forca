using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JogoDaForca.Models
{
    public class ForcaJogo
    {
        public int Erros { get; set; }
        public bool Terminou { get; set; }
        public bool Venceu { get; set; }
        public string PalavraSecreta { get; set; }
        public string PalavraOculta { get; set; }

        private HashSet<char> LetrasTentadas;

        private int ErrosMaximos = 6;

        public ForcaJogo()
        {
            PalavraSecreta = "";
            PalavraOculta = "";
            LetrasTentadas = new HashSet<char>();
        }

        public void Iniciar()
        {
            Console.Clear();
            Console.WriteLine("Bem-vindo ao Jogo da Forca!");
            Console.WriteLine("Digite 'sair' a qualquer momento para encerrar o jogo.");
            Console.WriteLine("Digite a palavra secreta: ");
            PalavraSecreta = (Console.ReadLine() ?? "").ToUpper();

            LetrasTentadas = new HashSet<char>();
            Erros = 0;
            Terminou = false;
            Venceu = false;

            AtualizarPalavraOculta();
            Console.Clear();

        }
        public void TentarLetra(char letra)
        {
            letra = char.ToUpper(letra);
            if (LetrasTentadas.Contains(letra) || Terminou)
                return;

            LetrasTentadas.Add(letra);

            if (!PalavraSecreta.Contains(letra))
            {
                Erros++;
                if (Erros >= ErrosMaximos)
                {
                    Terminou = true;
                    Venceu = false;
                }
            }
            else
            {
                AtualizarPalavraOculta();
                if (!PalavraOculta.Contains('_'))
                {
                    Terminou = true;
                    Venceu = true;
                }
            }
        }
        private void AtualizarPalavraOculta()
        {
            PalavraOculta = string.Join(" ",
                PalavraSecreta.Select(letra =>
                    LetrasTentadas.Contains(letra) ? letra : '_'
                )
            );
        }
        
    }
}