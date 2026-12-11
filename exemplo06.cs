int opcao ;
double t; 
do
{
    Console.WriteLine("1- celsius par fahrenheit");
    Console.WriteLine("2- Fahrenheit para celsius");
    Console.WriteLine("0- sair");
    Console.WriteLine("Opção: ");
    opcao= int.Parse(Console.ReadLine());
    switch (opcao)
    {
        case 1:
        Console.Write("Graus Celsius:");
        t=double.Parse(Console.ReadLine());
        Console.WriteLine($"{t* 1.8 + 32} F"); break;
        case 2:
        Console.Write("Graus Fahrenheit:");
        t= double.Parse(Console.ReadLine());
        Console.WriteLine($"{(t-32)/1.8} C"); break;
        case 0:
        Console.WriteLine(" ATé logo!!"); break;
        default:
        Console.WriteLine("Opcao Invalida");break;


    }
} while (opcao!=0);