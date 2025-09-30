
namespace DesafioFinal
{
    public class Heroi : Entidade
    {
        public TipoClasse Classe { get; set; }
        public int Forca { get; set; }

        public Heroi(string nome, TipoClasse classe, int forca, int vidaInicial)
            : base(nome, vidaInicial, classe)
        {
            Classe = classe;
            Forca = forca;
        }

        public override void Atacar(Icombate alvo)
        {
            string tipoAtaque = Classe switch
            {
                TipoClasse.Guerreiro => "golpe de espada",
                TipoClasse.Mago => "bola de fogo",
                TipoClasse.Arqueiro => "flecha certeira",
                _ => "ataque"
            };

            Console.WriteLine($"{Nome} ataca {alvo.Nome} com {tipoAtaque}, causando {Forca} de dano!");
            alvo.ReceberDano(Forca);
        }

        public void UsarPocao()
        {
            UsarPocao(20);
        }

        public void UsarPocao(int pontosDeCura)
        {
            PontosDeVida += pontosDeCura;
            Console.WriteLine($"{Nome} usou uma poção e recuperou {pontosDeCura} pontos de vida. Vida atual: {PontosDeVida}");
        }
    }
}