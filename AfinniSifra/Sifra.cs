using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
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

    private static readonly Regex VzorZnacek = new Regex(
        string.Join("|", new[] { ZnackaMezera }.Concat(ZnackyCisel).OrderByDescending(z => z.Length)));

    public static readonly int[] PripustnaA =
        Enumerable.Range(1, Modul - 1).Where(a => Nsd(a, Modul) == 1).ToArray();

    // % v C# vraci pro zaporna cisla zaporny vysledek (-3 % 26 = -3)
    public static int Mod(int x, int m = Modul) => ((x % m) + m) % m;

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

    // rozsireny Eukleiduv algoritmus
    public static int ModularniInverze(int a, int m = Modul)
    {
        int stareR = Mod(a, m), r = m;
        int stareX = 1, x = 0;
        while (r != 0)
        {
            int podil = stareR / r;
            (stareR, r) = (r, stareR - podil * r);
            (stareX, x) = (x, stareX - podil * x);
        }
        if (stareR != 1)
            throw new ChybaVstupuException($"Číslo {a} nemá inverzi modulo {m} (není s {m} nesoudělné).");
        return Mod(stareX, m);
    }

    public static (int a, int b) OverKlic(int a, int b)
    {
        a = Mod(a);
        b = Mod(b);
        if (Nsd(a, Modul) != 1)
            throw new ChybaVstupuException(
                $"Klíč a = {a} je soudělný s 26, k takovému a neexistuje inverze. " +
                $"Přípustné hodnoty: {string.Join(", ", PripustnaA)}.");
        return (a, b);
    }

    public static (int a, int b) NactiKlic(string textA, string textB)
    {
        textA = textA.Trim();
        textB = textB.Trim();
        if (textA == "" || textB == "")
            throw new ChybaVstupuException("Zadejte oba klíče a i b.");
        if (!int.TryParse(textA, NumberStyles.Integer, CultureInfo.InvariantCulture, out int a))
            throw new ChybaVstupuException($"Klíč a musí být celé číslo (zadáno „{textA}“).");
        if (!int.TryParse(textB, NumberStyles.Integer, CultureInfo.InvariantCulture, out int b))
            throw new ChybaVstupuException($"Klíč b musí být celé číslo (zadáno „{textB}“).");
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
        return vysledek.ToString().Normalize(NormalizationForm.FormC);
    }

    public static string FiltrujText(string text)
    {
        string upraveny = OdstranDiakritiku(text.Replace("\r\n", "\n")).ToUpperInvariant();
        var znaky = new StringBuilder();
        foreach (char znak in upraveny)
        {
            if (Abeceda.Contains(znak) || Cislice.Contains(znak))
                znaky.Append(znak);
            else if (char.IsWhiteSpace(znak))
                znaky.Append(' ');
        }
        return znaky.ToString().Trim(' ');
    }

    public static List<char> VynechaneZnaky(string text)
    {
        var vynechane = new List<char>();
        foreach (char znak in OdstranDiakritiku(text).ToUpperInvariant())
        {
            bool povoleny = Abeceda.Contains(znak) || Cislice.Contains(znak) || char.IsWhiteSpace(znak);
            if (!povoleny && !vynechane.Contains(znak))
                vynechane.Add(znak);
        }
        return vynechane;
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
            nalez.Value == ZnackaMezera
                ? " "
                : Array.IndexOf(ZnackyCisel, nalez.Value).ToString(CultureInfo.InvariantCulture));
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

        string ciste = string.Concat(sifrovanyText.Where(z => !char.IsWhiteSpace(z))).ToUpperInvariant();
        if (ciste == "")
            throw new ChybaVstupuException("Zadejte šifrový text k dešifrování.");

        var nepovolene = ciste.Where(z => !Abeceda.Contains(z)).Distinct().OrderBy(z => z).ToList();
        if (nepovolene.Count > 0)
            throw new ChybaVstupuException(
                "Šifrový text smí obsahovat jen písmena A–Z a mezery. " +
                $"Nepovolené znaky: {string.Join(" ", nepovolene)}");

        var otevreny = new StringBuilder();
        foreach (char znak in ciste)
        {
            int st = Abeceda.IndexOf(znak);
            int ot = Mod(aInverze * (st - b));
            otevreny.Append(Abeceda[ot]);
        }
        return ObnovMezeryACisla(otevreny.ToString());
    }

    // jen pro vypis mezikroku v GUI - znacky XMEZERAX apod. zustanou
    public static string DesifrujSeZnackami(string sifrovanyText, int a, int b)
    {
        (a, b) = OverKlic(a, b);
        int aInverze = ModularniInverze(a);
        var vysledek = new StringBuilder();
        foreach (char znak in sifrovanyText.ToUpperInvariant())
        {
            int st = Abeceda.IndexOf(znak);
            if (st >= 0)
                vysledek.Append(Abeceda[Mod(aInverze * (st - b))]);
        }
        return vysledek.ToString();
    }
}
