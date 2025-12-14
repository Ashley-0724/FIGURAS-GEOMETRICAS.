//Clase

public class Cuadrado : Figura
{
    public double Base { get; set; }
    public double Altura { get; set; }

    public Cuadrado(double Base, double Altura)
    {
        this.Base = Base;
        this.Altura = Altura;
    }

    public override double CalcularArea()
    {
        return Base * Altura;
    }

    public override double CalcularPerimetro()
    {
        return 2 * (Base + Altura);
    }
}
