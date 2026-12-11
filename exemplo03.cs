double a, b ;
string op;
Console.Write("Primeiro numero: ");
a= double.Parse(Console.ReadLine());
Console.Write("Operação (+, -, *, /): ");
op= Console.ReadLine();
Console.Write("Segundo numero: ");
b= double.Parse(Console.ReadLine());
switch (op)
{
    case "-":
    Console.WriteLine($"RESULTADO: {a-b}"); break;
    case "+":
    Console.WriteLine($"RESULTADO:{a+b}"); break;
    case "*":
    Console.WriteLine($"RESULTADO:{a*b}"); break;
    case "/":
    if(b==0)
    {
        Console.WriteLine("Não é possivel dividir por 0");
    }
    else
    {
        Console.WriteLine($"RESULTADO:{a/b}");
    }
    break;
    default:
    Console.WriteLine("Operação invalida"); break;
   
}