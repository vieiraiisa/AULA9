// Declara as variaveis e mostra a bibiblioteca
using System.Numerics;
 
double a, b, c, delta;
Complex raizDelta, x1, x2;
 // Mostra a mensagem para o usuario
Console.WriteLine("Digite as constantes a, b e c, " +
    "separadas pela tecla ENTER: ");
a = double.Parse(Console.ReadLine());
 // mostra se a é igual a 0, mostrar a mensagem e encerra do programa
if (a == 0)
{
    Console.WriteLine("Uma equacao quadratica " +
        "necessita que o valor de a " +
        "seja diferente de 0");
    return;
}
 // le os valores que o usuario digitou e declara as variaveis
b = double.Parse(Console.ReadLine());
c = double.Parse(Console.ReadLine());
 
delta = (b * b) - 4 * a * c;
 
// calcula  a raiz quadrada do delta, e calcula o valor de x1 e x2.
raizDelta = Complex.Sqrt(delta);
x1 = (-b + raizDelta) / (2 * a);
x2 = (-b - raizDelta) / (2 * a);
 // se delta for maior ou igual que zero, mostra que o x1 e x2 é uma variavel real.
if (delta >= 0)
{
    Console.WriteLine($"As raizes para {a}, {b} e {c} " +
        $"sao {x1.Real} e {x2.Real}.");
}
//informa que se caso ao contrario, fala que voce tem duas raizes complexas, mostra o resultado, juntando as informaçoes qque o usuario digitou informando as raizes complexas.
else
{
    Console.WriteLine("Voce tem duas raizes complexas");
 
    Console.WriteLine($"As raizes para {a}, {b} e {c} sao:");
    Console.WriteLine($"x1 = {x1.Real} + {x1.Imaginary}i");
    Console.WriteLine($"x2 = {x2.Real} - {-x2.Imaginary}i");
}
 