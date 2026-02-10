//ATIVIDADES 09/02

// atividade 1.1

// Console.Write("Digite o primeiro número: ");
// double número1 = double.Parse(Console.ReadLine());

// Console.Write("Digite o segundo número: ");
// double número2 = double.Parse(Console.ReadLine());

// double soma = número1 + número2;
// double sub  = número1 - número2;
// double mult = número1 * número2;
// double div  = número1 / número2;

// Console.WriteLine("Resultados:");
// Console.WriteLine("Soma: " + soma);
// Console.WriteLine("Subtração: " + sub);
// Console.WriteLine("Multiplicação: " + mult);
// Console.WriteLine("Divisão: " + div.ToString("F2"));


// atividade 1.2

// Console.Write("Digite um número: ");
//         double numero = Convert.ToDouble(Console.ReadLine());

//         double dobro = numero * 2;
//         double triplo = numero * 3;

//         Console.WriteLine("Resultados:");
//         Console.WriteLine("Dobro de " + numero + " : " + dobro);
//         Console.WriteLine("Triplo de " + numero + " : " + triplo);


// atividade 1.3
// Console.Write("Digite teu nome: ");
// string nome = Console.ReadLine();

// Console.WriteLine($"Boa tarde, {nome}!");


// atividade 1.4
// Console.WriteLine("Digite tua idade: ");
// double idade = double.Parse(Console.ReadLine());

// double mais10 = idade + 10;
// Console.WriteLine("Daqui a 10 terás " + mais10 + " anos!");


// atividade 2.1
// Console.Write("Digite um número: ");
// double número = double.Parse(Console.ReadLine());

// if(número % 2 == 0)
// {
//     Console.WriteLine("Esse número é par");
// } else
// {
//     Console.WriteLine("Esse número é ímpar");
// }


// atividade 2.2
// Console.Write("Digite o primeiro número: ");
// double número1 = double.Parse(Console.ReadLine());

// Console.Write("Digite o segundo número: ");
// double número2 = double.Parse(Console.ReadLine());

// if(número1 > número2)
// {
//     Console.WriteLine(número1 + " é maior quanto " + número2);
// } else if(número1 < número2)
// {
//     Console.WriteLine(número1 + " é menor quanto " + número2);
// } else
// {
//     Console.WriteLine("Ambos são iguais");
// }


// atividade 2.3
// Console.Write("Digite a nota do estudante: ");
// double nota = double.Parse(Console.ReadLine());

// if(nota > 6)
// {
//     Console.WriteLine("O estudante está aprovado");
// }else if(nota < 6)
// {
//     Console.WriteLine("O estudante está reprovado");
// } else
// {
//     Console.WriteLine("O estudante está em recuperação");
// }


// atividade 2.4
// Console.Write("Digite tua idade: ");
// double idade = double.Parse(Console.ReadLine());

// if(idade < 18)
// {
//     Console.WriteLine("Tu és menor de idade");
// } else if(idade > 18)
// {
//     Console.WriteLine("Tu és maior de idade");
// } else if(idade >=60)
// {
//     Console.WriteLine("Tu és idoso");
// } else
// {
//     Console.WriteLine(ERROR!);
// }


// atividade 2.5
// Console.Write("Digite um número: ");
// double número = double.Parse(Console.ReadLine());

// if(número > 0)
// {
//     Console.WriteLine(número + " é positivo");
// } else if(número < 0)
// {
//     Console.WriteLine(número + " é neagtivo");
// } else
// {
//     Console.WriteLine("Zero não é considerado negativo nem quanto positivo");
// }

//3.1
// class Program
// {
//     static void Main()
//     {
//         for (int i = 1; i <= 10; i++)
//         {
//             Console.WriteLine(i);
//         }
//     }
// }


//3.2
// class Program
// {
//     static void Main()
//     {
//         for (int i = 1; i <= 50; i++)
//         {
//             if (i % 2 == 0)
//             {
//                 Console.WriteLine(i);
//             }
//         }
//     }
// }


//3.3

// class Program
// {
//     static void Main()
//     {
//         Console.Write("Digite um número: ");
//         int numero = int.Parse(Console.ReadLine());

//         for (int i = 1; i <= 10; i++)
//         {
//             Console.WriteLine($"{numero} x {i} = {numero * i}");
//         }
//     }
// }

//3.4

// class Program
// {
//     static void Main()
//     {
//         int numero;
//         int soma = 0;

//         do
//         {
//             Console.Write("Digite um número (0 para sair): ");
//             numero = int.Parse(Console.ReadLine());
//             soma += numero;
//         }
//         while (numero != 0);

//         Console.WriteLine("Soma total: " + soma);
//     }
// }


//  ATIVIDADE DIA 10/02
using senai_atv;

Triangulo trianguloA = new Triangulo();
Triangulo trianguloB = new Triangulo();

Console.WriteLine("Entre com as medidas do triangulo A");
trianguloA.A = double.Parse(Console.ReadLine());
trianguloA.B = double.Parse(Console.ReadLine());
trianguloA.C = double.Parse(Console.ReadLine());

double areaA = trianguloA.Area();

Console.WriteLine("Entre com as medidas do triangulo B");
trianguloB.A = double.Parse(Console.ReadLine());
trianguloB.B = double.Parse(Console.ReadLine());
trianguloB.C = double.Parse(Console.ReadLine());

double areaB = trianguloA.Area();

if (areaA > areaB)
{
    Console.WriteLine("Maior area: A");
}
else
{
    Console.WriteLine("Maior area: B");
}