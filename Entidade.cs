namespace DesafioFinal
{
    public abstract class Entidade : Icombate
    {
        public string Nome { get; set; }
        public int PontosDeVida { get; protected set; }
        public TipoClasse Classe { get; set; }

        public Entidade(string nome, int pontosDeVida, TipoClasse classe)
        {
            Nome = nome;
            PontosDeVida = pontosDeVida;
            Classe = classe;
        }

        public virtual void ReceberDano(int dano)
        {
            PontosDeVida -= dano;
            if (PontosDeVida < 0) PontosDeVida = 0;

            Console.WriteLine($"{Nome} recebeu {dano} de dano | Vida restante: {PontosDeVida}");
        }

        public abstract void Atacar(Icombate alvo);
    }
}
