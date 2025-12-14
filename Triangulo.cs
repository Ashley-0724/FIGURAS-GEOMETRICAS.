//Clase

public class Triangulo : Figura
{
    public double Base { get; set; }
    public double Altura { get; set; }

    public Triangulo(double Base, double Altura)
    {
        this.Base = Base;
        this.Altura = Altura;
    }

    public override double CalcularArea()
    {
        return (Base * Altura) / 2;
    }

    public override double CalcularPerimetro()
    {
        double hipotenusa = Math.Sqrt(Base * Base + Altura * Altura);
        return Base + Altura + hipotenusa;
    }
}
