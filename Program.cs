
string fraseDigitada, fraseMemeToNervoso;
Console.Write("Usuário, o que você pensa sobre mim? ");
fraseDigitada = Console.ReadLine()!;

fraseMemeToNervoso =
    $"{fraseDigitada.Remove(3)}... NÃO, PERA.\nTô nervoso";

Console.WriteLine(fraseMemeToNervoso);
