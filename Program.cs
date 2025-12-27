using JogoDaForca.Models;

ForcaJogo jogo = new ForcaJogo();
DesenhoForca desenho = new DesenhoForca();

jogo.Iniciar();

while (!jogo.Terminou)
{
    Console.Clear();
    desenho.MostrarEtapa(jogo.Erros);
    Console.WriteLine($"Palavra: {jogo.PalavraOculta}");
    Console.Write("Digite uma letra: ");
    char letra = Console.ReadKey().KeyChar;
    jogo.TentarLetra(letra);
}

Console.Clear();
desenho.MostrarEtapa(jogo.Erros);

Console.WriteLine("\nPalavra final: " + jogo.PalavraSecreta);
Console.WriteLine(jogo.Venceu ? "🎉 Você venceu!" : "💀 Você perdeu!");