
namespace DesafioFinal
{
    public class Monstro : Entidade
    {
        public int DanoBase { get; set; }

        public Monstro(string nome, int vida, int danoBase)
            : base(nome, vida, TipoClasse.Guerreiro)
        {
            DanoBase = danoBase;
        }
        public override void Atacar(Icombate alvo)
        {
            Console.WriteLine($"{Nome} ataca {alvo.Nome} causando {DanoBase} de dano!");
            alvo.ReceberDano(DanoBase);
        }
    }

}