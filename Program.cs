using System;

Console.WriteLine("FIGURAS GEOMETRICAS");
Console.WriteLine();

// ================== CUADRADO ==================
Cuadrado cuadrado = new Cuadrado(5, 5);

Console.WriteLine("CUADRADO   | VALOR");
Console.WriteLine("------------------");
Console.WriteLine("Base       | " + cuadrado.Base);
Console.WriteLine("Altura     | " + cuadrado.Altura);
Console.WriteLine("Área       | " + cuadrado.CalcularArea());
Console.WriteLine("Perímetro  | " + cuadrado.CalcularPerimetro());

Console.WriteLine();

// ================== TRIANGULO ==================
Triangulo triangulo = new Triangulo(4, 4);

Console.WriteLine("TRIANGULO  | VALOR");
Console.WriteLine("------------------");
Console.WriteLine("Base       | " + triangulo.Base);
Console.WriteLine("Altura     | " + triangulo.Altura);
Console.WriteLine("Área       | " + triangulo.CalcularArea());
Console.WriteLine("Perímetro  | " + triangulo.CalcularPerimetro());

Console.WriteLine();
