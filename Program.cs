﻿
double notaUm, notaDois, notaTres, notaQuatro, media;

Console.Clear();

Console.WriteLine("-- MEDIA --");
Console.WriteLine();
Console.WriteLine("Digite suas notas abaixo.");

Console.Write("Nota 1: ");
notaUm = Convert.ToDouble(Console.ReadLine());

Console.Write("Nota 2: ");
notaDois = Convert.ToDouble(Console.ReadLine());

Console.Write("Nota 3: ");
notaTres = Convert.ToDouble(Console.ReadLine());

Console.Write("Nota 4: ");
notaQuatro = Convert.ToDouble(Console.ReadLine());

if (notaUm < 0 || notaUm > 10 ||
    notaDois < 0 || notaDois > 10 ||
    notaTres < 0 || notaTres > 10 ||
    notaQuatro < 0 || notaQuatro > 10)
{
    Console.WriteLine();
    Console.WriteLine("Digite somente notas entre 0 e 10.");
}
else
{
    media = (notaUm + notaDois + notaTres + notaQuatro) / 4;

    Console.WriteLine();
    Console.WriteLine("Sua media foi: " + media.ToString("N1"));

    if (media < 5)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Resultado: Reprovado");
    }
    else if (media < 6)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Resultado: Em recuperacao");
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Resultado: Aprovado");
    }
}

Console.ResetColor();

Console.WriteLine();
Console.WriteLine("Obrigado por utilizar meu programa!");
Console.ReadKey();
