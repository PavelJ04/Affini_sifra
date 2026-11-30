using System.Linq;
using AfinniSifra;
using Xunit;

namespace AfinniSifra.Tests;

public class MatematikaTests
{
    [Fact]
    public void Nsd()
    {
        Assert.Equal(1, Sifra.Nsd(3, 26));
        Assert.Equal(13, Sifra.Nsd(13, 26));
        Assert.Equal(26, Sifra.Nsd(0, 26));
    }

    [Fact]
    public void ModulVraciKladneCislo()
    {
        Assert.Equal(23, Sifra.Mod(-3));
        Assert.Equal(3, Sifra.Mod(29));
    }

    [Fact]
    public void PripustnaA()
    {
        Assert.Equal(new[] { 1, 3, 5, 7, 9, 11, 15, 17, 19, 21, 23, 25 }, Sifra.PripustnaA);
    }

    [Fact]
    public void Inverze()
    {
        foreach (int a in Sifra.PripustnaA)
            Assert.Equal(1, a * Sifra.ModularniInverze(a) % 26);
        Assert.Equal(9, Sifra.ModularniInverze(3));
    }

    [Fact]
    public void InverzeNeexistuje()
    {
        Assert.Throws<ChybaVstupuException>(() => Sifra.ModularniInverze(13));
    }
}

public class KlicTests
{
    [Fact]
    public void SpravnyKlic() => Assert.Equal((3, 5), Sifra.NactiKlic(" 3 ", "5"));

    [Fact]
    public void Normalizace() => Assert.Equal((3, 25), Sifra.NactiKlic("29", "-1"));

    [Theory]
    [InlineData("2")]
    [InlineData("13")]
    [InlineData("26")]
    [InlineData("0")]
    [InlineData("4")]
    public void SoudelneA(string a)
    {
        Assert.Throws<ChybaVstupuException>(() => Sifra.NactiKlic(a, "5"));
    }

    [Theory]
    [InlineData("x", "5")]
    [InlineData("3", "b")]
    [InlineData("3.5", "1")]
    [InlineData("", "1")]
    [InlineData("3", "")]
    public void NeciselnyKlic(string a, string b)
    {
        Assert.Throws<ChybaVstupuException>(() => Sifra.NactiKlic(a, b));
    }
}

public class FiltraceTests
{
    [Fact]
    public void PrikladZeZadani() =>
        Assert.Equal("AHOJ PEPO SEJDEME SE V 5 U MOSTU",
                     Sifra.FiltrujText("Ahoj Pepo, sejdeme se v 5 u mostu."));

    [Fact]
    public void Diakritika() =>
        Assert.Equal("PRILIS ZLUTOUCKY KUN UPEL DABELSKE ODY",
                     Sifra.FiltrujText("Příliš žluťoučký kůň úpěl ďábelské ódy"));

    [Fact]
    public void SpecialniZnakyAMezery() =>
        Assert.Equal("AB     C", Sifra.FiltrujText("  a!>.-b \t\n  c?  "));

    [Fact]
    public void MezeryZustavajiNaStejnychMistech()
    {
        const string text = "Ahoj  Pepo   ahoj";
        Assert.Equal("AHOJ  PEPO   AHOJ", Sifra.Desifruj(Sifra.Sifruj(text, 3, 5), 3, 5));
    }

    [Fact]
    public void KonecRadkuWindows() =>
        Assert.Equal("A B", Sifra.FiltrujText("a\r\nb"));

    [Fact]
    public void VynechaneZnaky() =>
        Assert.Equal(new[] { ',', '!' }, Sifra.VynechaneZnaky("Ahoj, Pepo!"));

    [Fact]
    public void Znacky()
    {
        Assert.Equal("VXMEZERAXXPETX", Sifra.PripravText("v 5"));
        Assert.Equal("V 5", Sifra.ObnovMezeryACisla("VXMEZERAXXPETX"));
    }

    [Fact]
    public void VsechnyCislice()
    {
        const string text = "0123456789 9 8";
        Assert.Equal(text, Sifra.ObnovMezeryACisla(Sifra.PripravText(text)));
    }

    [Fact]
    public void XPredZnackou() =>
        Assert.Equal("MAX 5 X", Sifra.ObnovMezeryACisla(Sifra.PripravText("MAX 5 X")));

    [Fact]
    public void Petice()
    {
        Assert.Equal("ABCDE FGHIJ KL", Sifra.RozdelPoPeticich("ABCDEFGHIJKL"));
        Assert.Equal("ABCDE", Sifra.RozdelPoPeticich("ABCDE"));
    }
}

public class SifraTests
{
    [Fact]
    public void ANaF() => Assert.Equal("F", Sifra.Sifruj("A", 3, 5));

    [Fact]
    public void SifrovaAbeceda()
    {
        Assert.Equal("FILORUXADGJMPSVYBEHKNQTWZC", Sifra.SifrovaAbeceda(3, 5));
        Assert.Equal(Sifra.Abeceda, Sifra.SifrovaAbeceda(1, 0));
        foreach (int a in Sifra.PripustnaA)
            Assert.Equal(Sifra.Abeceda, string.Concat(Sifra.SifrovaAbeceda(a, 7).OrderBy(z => z)));
    }

    [Fact]
    public void ZnamyVysledek() =>
        Assert.Equal(
            "FAVGW PRCRE FWYRY VWPRC REFWH RGORP RWPRC REFWH RWPRC REFWQ WPRCR EFWWY RKWWP RCREF WNWPR CREFW PVHKN",
            Sifra.Sifruj("Ahoj Pepo, sejdeme se v 5 u mostu.", 3, 5));

    [Fact]
    public void TamAZpetVsechnyKlice()
    {
        const string text = "Ahoj Pepo, sejdeme se v 5 u mostu. Žluťoučký kůň 2024!";
        string ocekavany = Sifra.FiltrujText(text);
        foreach (int a in Sifra.PripustnaA)
            for (int b = 0; b < 26; b++)
                Assert.Equal(ocekavany, Sifra.Desifruj(Sifra.Sifruj(text, a, b), a, b));
    }

    [Fact]
    public void DesifrovaniTolerujeMezeryAMalaPismena()
    {
        string st = Sifra.Sifruj("utok za usvitu", 5, 8);
        Assert.Equal("UTOK ZA USVITU", Sifra.Desifruj(st.ToLowerInvariant().Replace(" ", "\n  "), 5, 8));
    }

    [Fact]
    public void DesifrovaniNeplatneZnaky() =>
        Assert.Throws<ChybaVstupuException>(() => Sifra.Desifruj("ABC1D", 3, 5));

    [Fact]
    public void PrazdnyVstup()
    {
        Assert.Throws<ChybaVstupuException>(() => Sifra.Sifruj("!!! ...", 3, 5));
        Assert.Throws<ChybaVstupuException>(() => Sifra.Desifruj("   ", 3, 5));
    }

    [Fact]
    public void SpatneA()
    {
        Assert.Throws<ChybaVstupuException>(() => Sifra.Sifruj("AHOJ", 13, 5));
        Assert.Throws<ChybaVstupuException>(() => Sifra.Desifruj("AHOJ", 2, 5));
    }
}
