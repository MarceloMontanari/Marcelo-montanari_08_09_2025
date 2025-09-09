namespace jokenpo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int jogador, escolhaJogador, escolhaComputador, escolhaJogador2, empate, jogador1, maquina, jogador2;
            string jogardenovo;
            empate = 0;
            maquina = 0;
            jogador1 = 0;
            jogador2 = 0;
            bool maisumjogo, jogadores;

            Console.WriteLine("Você quer jogar com quantos jogadores?(1/2)");
            jogador = int.Parse(Console.ReadLine());



            if (jogador == 1);
            {
                maisumjogo = true;
                while (maisumjogo)
                {

                    Console.WriteLine(" Jokenpô ");
                    Console.WriteLine("Escolha uma opção:");
                    Console.WriteLine("1 - Pedra");
                    Console.WriteLine("2 - Papel");
                    Console.WriteLine("3 - Tesoura");
                    escolhaJogador = int.Parse(Console.ReadLine());

                    Random random = new Random();

                    escolhaComputador = random.Next(1, 3);
                    string[] opcoes = { "Pedra", "Papel", "Tesoura" };


                    Console.WriteLine($"\nVocê escolheu: {opcoes[escolhaJogador - 1]}");
                    Console.WriteLine($"Computador escolheu: {opcoes[escolhaComputador - 1]}\n");


                    if (escolhaJogador == escolhaComputador)
                    {
                        Console.WriteLine("Empate!");
                        empate = empate + 1;
                    }
                    else if ((escolhaJogador == 1 && escolhaComputador == 3) ||  // pedra vs tesora
                             (escolhaJogador == 2 && escolhaComputador == 1) ||  // papel vs pedra
                             (escolhaJogador == 3 && escolhaComputador == 2))    // tesoura vs papel
                    {
                        Console.WriteLine("Jogador 1 venceu!");
                        jogador1 = jogador1 + 1;
                    }
                    else
                    {
                        Console.WriteLine("Computador venceu!");
                        maquina = maquina + 1;
                    }

                    Console.WriteLine(" Jogador 1 = {0}", jogador1);
                    Console.WriteLine(" Jogador 2 = {0} ", jogador2);
                    Console.WriteLine(" Computador = {0}", maquina);
                    Console.WriteLine(" Empate = {0} ", empate);

                    Console.WriteLine("Continuar jogando? ");
                    Console.WriteLine("1. Continuar ");
                    Console.WriteLine("2. Sair do Jogo ");
                    jogardenovo = Console.ReadLine();
                    if (jogardenovo == "2")
                        maisumjogo = false;

                } while (true); Console.WriteLine("");
            }
            if (jogador == 2) ;
            {
                jogadores = true;
                while (jogadores)
                {

                    Console.WriteLine(" Jokenpô ");
                    Console.WriteLine("Escolha uma opção:");
                    Console.WriteLine("1 - Pedra");
                    Console.WriteLine("2 - Papel");
                    Console.WriteLine("3 - Tesoura");
                    Console.WriteLine("Jogador1, escolha.");
                    escolhaJogador = int.Parse(Console.ReadLine());
                    Console.WriteLine("Jogador2, escolha.");
                    escolhaJogador2 = int.Parse(Console.ReadLine());
                    string[] opcoesonline = { "Pedra", "Papel", "Tesoura" };


                    Console.WriteLine($"\nVocê escolheu: {opcoesonline[escolhaJogador - 1]}");
                    Console.WriteLine($"O outro jogador escolheu: {opcoesonline[escolhaJogador2 - 1]}\n");


                    if (escolhaJogador == escolhaJogador2)
                    {
                        Console.WriteLine("Empate!");
                        empate = empate + 1;
                    }
                    else if ((escolhaJogador == 1 && escolhaJogador2 == 3) ||  // pedra vs tesora
                             (escolhaJogador == 2 && escolhaJogador2 == 1) ||  // papel vs pedra
                             (escolhaJogador == 3 && escolhaJogador2 == 2))    // tesoura vs papel
                    {
                        Console.WriteLine("Jogador 1 venceu!");
                        jogador1 = jogador1 + 1;
                    }
                    else
                    {
                        Console.WriteLine("Jogador 2 venceu!");
                        jogador2 = jogador2 + 1;
                    }

                    Console.WriteLine(" Jogador 1 = {0}", jogador1);
                    Console.WriteLine(" Jogador 2 = {0} ", jogador2);
                    Console.WriteLine(" Computador = {0}", maquina);
                    Console.WriteLine(" Empate = {0} ", empate);

                    Console.WriteLine("Continuar jogando? ");
                    Console.WriteLine("1. Continuar ");
                    Console.WriteLine("2. Sair do Jogo ");
                    jogardenovo = Console.ReadLine();
                    if (jogardenovo == "2")
                        jogadores = false;

                    
                } while (true) ;
            }
  
        }
    }
}