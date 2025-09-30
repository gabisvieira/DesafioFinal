namespace DesafioFinal
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Digite o nome do seu herói:");
            string nomeHeroi = Console.ReadLine();

            Console.WriteLine("Escolha a classe do seu herói:");
            Console.WriteLine("1 - Guerreiro");
            Console.WriteLine("2 - Mago");
            Console.WriteLine("3 - Arqueiro");

            int escolhaClasse;
            while (!int.TryParse(Console.ReadLine(), out escolhaClasse) || escolhaClasse < 1 || escolhaClasse > 3)
            {
                Console.WriteLine("Escolha inválida. Digite 1, 2 ou 3:");
            }

            TipoClasse classeHeroi = escolhaClasse switch
            {
                1 => TipoClasse.Guerreiro,
                2 => TipoClasse.Mago,
                3 => TipoClasse.Arqueiro,
                _ => TipoClasse.Guerreiro
            };

            Heroi heroi = classeHeroi switch
            {
                TipoClasse.Guerreiro => new Heroi(nomeHeroi, classeHeroi, forca: 20, vidaInicial: 140),
                TipoClasse.Mago => new Heroi(nomeHeroi, classeHeroi, forca: 30, vidaInicial: 100),
                TipoClasse.Arqueiro => new Heroi(nomeHeroi, classeHeroi, forca: 25, vidaInicial: 110),
                _ => new Heroi(nomeHeroi, TipoClasse.Guerreiro, 25, 120)
            };

            Monstro orc = new Monstro("Orc", vida: 90, danoBase: 20);

            Console.WriteLine($"\n{heroi.Nome} ({heroi.Classe}) vs {orc.Nome}!\n");

            while (heroi.PontosDeVida > 0 && orc.PontosDeVida > 0)
            {
                Console.WriteLine($"{heroi.Nome} - Vida: {heroi.PontosDeVida}");
                Console.WriteLine($"{orc.Nome} - Vida: {orc.PontosDeVida}");
                Console.WriteLine("----------------");

                Console.WriteLine("Escolha sua ação:");
                Console.WriteLine("1 - Atacar");
                Console.WriteLine("2 - Usar Poção");

                int acao;
                while (!int.TryParse(Console.ReadLine(), out acao) || (acao != 1 && acao != 2))
                {
                    Console.WriteLine("Escolha inválida. Digite 1 ou 2:");
                }

                switch (acao)
                {
                    case 1:
                        heroi.Atacar(orc);
                        break;
                    case 2:
                        heroi.UsarPocao();
                        break;
                }

                if (orc.PontosDeVida > 0)
                {
                    orc.Atacar(heroi);
                }

                Console.WriteLine();
            }

            if (heroi.PontosDeVida > 0)
                Console.WriteLine($"{heroi.Nome} venceu a batalha!");
            else
                Console.WriteLine($"{heroi.Nome} foi derrotado pelo {orc.Nome}...");
        }
    }

}