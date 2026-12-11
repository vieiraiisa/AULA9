//usa os comandos no terminal
using System;
//organiza o programa
class Programa
{
    // Começa a executar o programa
    static void Main()
    //Declara as variaveis
    { double fahrenheit, celsius, kelvin;
    //Pede a temperatura para converter
    Console.Write(" Temperatura:");
    //Armanezena a informaçao inserida 
    fahrenheit= double.Parse(Console.ReadLine());
    //  Coloca a formula do Celsius para converter
    celsius= (fahrenheit-32)* 5.0/9;
    kelvin= celsius+ 273.15;
    //resultados do programa, exibindo em duas linhas
    Console.WriteLine($" {fahrenheit} F= {celsius:F1} C");
    Console.WriteLine($" {fahrenheit} F= {kelvin:F2} K");

    }
}