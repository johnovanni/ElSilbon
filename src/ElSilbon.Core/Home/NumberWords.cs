namespace ElSilbon.Core;

/// <summary>The numbers that he counts aloud, from 1 to 99.</summary>
public static class NumberWords
{
    private static readonly string[] SpanishSmall =
    [
        "", "uno", "dos", "tres", "cuatro", "cinco", "seis", "siete", "ocho", "nueve", "diez", "once", "doce", "trece", "catorce", "quince", "dieciséis", "diecisiete",
        "dieciocho", "diecinueve", "veinte", "veintiuno", "veintidós", "veintitrés", "veinticuatro", "veinticinco", "veintiséis", "veintisiete", "veintiocho", "veintinueve",
    ];

    private static readonly string[] SpanishTens = ["", "", "", "treinta", "cuarenta", "cincuenta", "sesenta", "setenta", "ochenta", "noventa"];

    private static readonly string[] EnglishSmall =
    [
        "", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen",
        "eighteen", "nineteen",
    ];

    private static readonly string[] EnglishTens = ["", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"];

    public static string Spanish(int number) => number < 30 ? SpanishSmall[number]
        : SpanishTens[number / 10] + (number % 10 == 0 ? "" : $" y {SpanishSmall[number % 10]}");

    public static string English(int number) => number < 20 ? EnglishSmall[number]
        : EnglishTens[number / 10] + (number % 10 == 0 ? "" : $"-{EnglishSmall[number % 10]}");
}
