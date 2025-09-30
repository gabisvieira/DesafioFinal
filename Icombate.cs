namespace DesafioFinal
{
    public interface Icombate
    {
        string Nome { get; }
        int PontosDeVida { get; }

        void Atacar(Icombate alvo);
        void ReceberDano(int dano);
    }
}
