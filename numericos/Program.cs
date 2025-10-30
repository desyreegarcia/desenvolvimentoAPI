using System;

class Program
{
    public static void Main()
    {
        short temperatura = -5;
        int populacao = 21000000;
        long distancia = 9876543210;
        float altura = 1.58f; //precisa colocar o f após o último número para reconhecer que é float
        double peso = 90;
        decimal salario = 2000.00m; //precisa colocar o m após o último número para reconhecer que é decimal
        int idade;

        Console.WriteLine($"Idade: "); //Antes das " colocar o $ e usar variavel entre {}
        idade = int.Parse(Console.ReadLine());

        string resultado = (idade >= 18) ? "Maior de idade" : "Menor de idade"; //Forma resumida de usar if, usar uma variavel para armazenar

        //string resultado = variavel para armazenar o retorno
        //(idade >= 18) = se for maior ou igual a 18
        //? "Maior de idade" = vai retornar este texto entre ""
        //: "Menor de idade" = se não for, vai retornar este texto entre ""


        Console.WriteLine($"{idade}");
        Console.WriteLine($"{resultado}");
    }
}