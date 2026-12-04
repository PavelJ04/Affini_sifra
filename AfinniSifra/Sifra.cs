using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace AfinniSifra;

public class ChybaVstupuException : Exception
{
    public ChybaVstupuException(string zprava) : base(zprava) { }
}

// Afinni sifra: ST = (a * OT + b) mod 26,  OT = a^-1 * (ST - b) mod 26
public static class Sifra
{
    public const string Abeceda = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    public const int Modul = 26;
    public const string Cislice = "0123456789";

    public const string ZnackaMezera = "XMEZERAX";

    // index v poli = cislice
    public static readonly string[] ZnackyCisel =
    {
        "XNULAX", "XJEDNAX", "XDVAX", "XTRIX", "XCTYRIX",
        "XPETX", "XSESTX", "XSEDMX", "XOSMX", "XDEVETX",
    };

    // hleda znacky zleva doprava, takze nevadi ani znacky hned za sebou
    private static readonly Regex VzorZnacek = new Regex(
        "XMEZERAX|XNULAX|XJEDNAX|XDVAX|XTRIX|XCTYRIX|XPETX|XSESTX|XSEDMX|XOSMX|XDEVETX");

    // % v C# vraci pro zaporna cisla zaporny vysledek (-3 % 26 = -3)
    public static int Mod(int x) => ((x % Modul) + Modul) % Modul;

    public static int Nsd(int x, int y)
    {
        x = Math.Abs(x);
        y = Math.Abs(y);
        while (y != 0)
        {
            int zbytek = x % y;
            x = y;
            y = zbytek;
        }
        return x;
    }

    // hleda x takove, aby a * x mod 26 = 1
    public static int ModularniInverze(int a)
    {
        for (int x = 1; x < Modul; x++)
        {
            if (Mod(a * x) == 1)
                return x;
        }
        throw new ChybaVstupuException($"Číslo {a} nemá inverzi modulo 26.");
    }

    public static (int a, int b) OverKlic(int a, int b)
    {
        a = Mod(a);
        b = Mod(b);
        if (Nsd(a, Modul) != 1)
            throw new ChybaVstupuException(
                $"Klíč a = {a} je soudělný s 26. Povolené hodnoty a: 1, 3, 5, 7, 9, 11, 15, 17, 19, 21, 23, 25.");
        return (a, b);
    }

    public static (int a, int b) NactiKlic(string textA, string textB)
    {
        if (!int.TryParse(textA.Trim(), out int a))
            throw new ChybaVstupuException("Klíč a musí být celé číslo.");
        if (!int.TryParse(textB.Trim(), out int b))
            throw new ChybaVstupuException("Klíč b musí být celé číslo.");
        return OverKlic(a, b);
    }

    public static string OdstranDiakritiku(string text)
    {
        string rozlozeny = text.Normalize(NormalizationForm.FormD);
        var vysledek = new StringBuilder();
        foreach (char znak in rozlozeny)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(znak) != UnicodeCategory.NonSpacingMark)
                vysledek.Append(znak);
        }
        return vysledek.ToString();
    }

    public static string FiltrujText(string text)
    {
        string upraveny = OdstranDiakritiku(text.Replace("\r\n", "\n")).ToUpper();
        var znaky = new StringBuilder();
        foreach (char znak in upraveny)
        {
            if (Abeceda.Contains(znak) || Cislice.Contains(znak))
                znaky.Append(znak);
            else if (char.IsWhiteSpace(znak))
                znaky.Append(' ');
        }
        return znaky.ToString().Trim();
    }

    public static string NahradMezeryACisla(string filtrovanyText)
    {
        var vysledek = new StringBuilder();
        foreach (char znak in filtrovanyText)
        {
            if (znak == ' ')
                vysledek.Append(ZnackaMezera);
            else if (Cislice.Contains(znak))
                vysledek.Append(ZnackyCisel[znak - '0']);
            else
                vysledek.Append(znak);
        }
        return vysledek.ToString();
    }

    public static string ObnovMezeryACisla(string text)
    {
        return VzorZnacek.Replace(text, nalez =>
        {
            if (nalez.Value == ZnackaMezera)
                return " ";
            return Array.IndexOf(ZnackyCisel, nalez.Value).ToString();
        });
    }

    public static string PripravText(string otevrenyText) => NahradMezeryACisla(FiltrujText(otevrenyText));

    public static string RozdelPoPeticich(string text)
    {
        var skupiny = new List<string>();
        for (int i = 0; i < text.Length; i += 5)
            skupiny.Add(text.Substring(i, Math.Min(5, text.Length - i)));
        return string.Join(" ", skupiny);
    }

    public static string SifrovaAbeceda(int a, int b)
    {
        (a, b) = OverKlic(a, b);
        var vysledek = new StringBuilder();
        for (int i = 0; i < Modul; i++)
            vysledek.Append(Abeceda[Mod(a * i + b)]);
        return vysledek.ToString();
    }

    public static string Sifruj(string otevrenyText, int a, int b)
    {
        (a, b) = OverKlic(a, b);
        string pripraveny = PripravText(otevrenyText);
        if (pripraveny == "")
            throw new ChybaVstupuException("Po vyfiltrování nezbyl žádný text k šifrování.");

        var sifrovany = new StringBuilder();
        foreach (char znak in pripraveny)
        {
            int ot = Abeceda.IndexOf(znak);
            int st = Mod(a * ot + b);
            sifrovany.Append(Abeceda[st]);
        }
        return RozdelPoPeticich(sifrovany.ToString());
    }

    public static string Desifruj(string sifrovanyText, int a, int b)
    {
        (a, b) = OverKlic(a, b);
        int aInverze = ModularniInverze(a);

        var otevreny = new StringBuilder();
        foreach (char znak in sifrovanyText.ToUpper())
        {
            if (char.IsWhiteSpace(znak))
                continue;
            if (!Abeceda.Contains(znak))
                throw new ChybaVstupuException(
                    $"Zašifrovaný text smí obsahovat jen písmena A-Z a mezery (nepovolený znak: {znak}).");

            int st = Abeceda.IndexOf(znak);
            int ot = Mod(aInverze * (st - b));
            otevreny.Append(Abeceda[ot]);
        }
        if (otevreny.Length == 0)
            throw new ChybaVstupuException("Zadejte zašifrovaný text.");

        return ObnovMezeryACisla(otevreny.ToString());
    }

    // jen pro vypis mezikroku v GUI - znacky XMEZERAX apod. zustanou
    public static string DesifrujSeZnackami(string sifrovanyText, int a, int b)
    {
        (a, b) = OverKlic(a, b);
        int aInverze = ModularniInverze(a);
        var vysledek = new StringBuilder();
        foreach (char znak in sifrovanyText.ToUpper())
        {
            int st = Abeceda.IndexOf(znak);
            if (st >= 0)
                vysledek.Append(Abeceda[Mod(aInverze * (st - b))]);
        }
        return vysledek.ToString();
    }
}
