using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;

namespace AfinniSifra;

public partial class MainWindow : Window
{
    private static readonly IBrush BarvaChyba = new SolidColorBrush(Color.Parse("#C0392B"));
    private static readonly IBrush BarvaOk = new SolidColorBrush(Color.Parse("#1E8449"));
    private static readonly IBrush BarvaZvyrazneni = new SolidColorBrush(Color.Parse("#2E6CDF"));
    private static readonly IBrush BarvaText = new SolidColorBrush(Color.Parse("#1B2433"));
    private static readonly IBrush BarvaSeda = new SolidColorBrush(Color.Parse("#9AA5BB"));
    private static readonly IBrush BarvaMrizka = new SolidColorBrush(Color.Parse("#D5DBE7"));
    private static readonly IBrush BarvaZahlavi = new SolidColorBrush(Color.Parse("#E4E8F0"));
    private static readonly FontFamily Mono = new FontFamily("Menlo, Consolas, Courier New");

    private readonly TextBlock[] bunkySifroveAbecedy = new TextBlock[Sifra.Modul];

    private string? posledniRezim;

    public MainWindow()
    {
        InitializeComponent();
        VytvorTabulkuAbeced();

        buttonSifruj.Click += ButtonSifruj_Click;
        buttonDesifruj.Click += ButtonDesifruj_Click;
        buttonKopirovat.Click += ButtonKopirovat_Click;
        buttonPrenest.Click += ButtonPrenest_Click;
        buttonVymazat.Click += ButtonVymazat_Click;

        textBoxKlicA.TextChanged += (_, _) => AktualizujKlic();
        textBoxKlicB.TextChanged += (_, _) => AktualizujKlic();

        textBlockPripustneA.Text =
            "Přípustné hodnoty a (nesoudělné s 26): " + string.Join(", ", Sifra.PripustnaA) +
            "      b může být libovolné celé číslo (počítá se mod 26)";

        textBoxKlicA.Text = "3";
        textBoxKlicB.Text = "5";
        AktualizujKlic();
        VymazVysledky();
    }

    private void VytvorTabulkuAbeced()
    {
        for (int i = 0; i < Sifra.Modul; i++)
            uniformGridAbecedy.Children.Add(VytvorBunku(i.ToString(CultureInfo.InvariantCulture), BarvaSeda, 11, BarvaZahlavi));
        for (int i = 0; i < Sifra.Modul; i++)
            uniformGridAbecedy.Children.Add(VytvorBunku(Sifra.Abeceda[i].ToString(), BarvaText, 15, null));
        for (int i = 0; i < Sifra.Modul; i++)
        {
            Border bunka = VytvorBunku("–", BarvaSeda, 15, null);
            bunkySifroveAbecedy[i] = (TextBlock)bunka.Child!;
            uniformGridAbecedy.Children.Add(bunka);
        }
    }

    private static Border VytvorBunku(string text, IBrush barva, double velikost, IBrush? pozadi)
    {
        return new Border
        {
            Height = 30,
            BorderBrush = BarvaMrizka,
            BorderThickness = new Avalonia.Thickness(0.5),
            Background = pozadi,
            Child = new TextBlock
            {
                Text = text,
                FontFamily = Mono,
                FontSize = velikost,
                FontWeight = FontWeight.Bold,
                Foreground = barva,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            },
        };
    }

    private void ZobrazAbecedy(int a, int b)
    {
        string sifrova = Sifra.SifrovaAbeceda(a, b);
        for (int i = 0; i < Sifra.Modul; i++)
        {
            bunkySifroveAbecedy[i].Text = sifrova[i].ToString();
            bunkySifroveAbecedy[i].Foreground = BarvaZvyrazneni;
        }
    }

    private void SkryjSifrovouAbecedu()
    {
        foreach (TextBlock bunka in bunkySifroveAbecedy)
        {
            bunka.Text = "–";
            bunka.Foreground = BarvaSeda;
        }
    }

    private static void OznacPole(TextBox pole, bool chyba)
    {
        if (chyba && !pole.Classes.Contains("chyba"))
            pole.Classes.Add("chyba");
        else if (!chyba)
            pole.Classes.Remove("chyba");
    }

    private void ZobrazChybu(string zprava)
    {
        textBlockStav.Foreground = BarvaChyba;
        textBlockStav.Text = "✖  " + zprava;
    }

    private void ZobrazInfo(string zprava)
    {
        textBlockStav.Foreground = BarvaOk;
        textBlockStav.Text = "✔  " + zprava;
    }

    private void AktualizujKlic()
    {
        string textA = (textBoxKlicA.Text ?? "").Trim();
        string textB = (textBoxKlicB.Text ?? "").Trim();

        bool aOk = int.TryParse(textA, NumberStyles.Integer, CultureInfo.InvariantCulture, out int a)
                   && Sifra.Nsd(Sifra.Mod(a), Sifra.Modul) == 1;
        bool bOk = int.TryParse(textB, NumberStyles.Integer, CultureInfo.InvariantCulture, out int b);

        OznacPole(textBoxKlicA, !aOk && textA != "");
        OznacPole(textBoxKlicB, !bOk && textB != "");

        if (aOk)
        {
            int aMod = Sifra.Mod(a);
            int aInverze = Sifra.ModularniInverze(aMod);
            textBlockInverze.Foreground = BarvaOk;
            textBlockInverze.Text = $"a⁻¹ = {aInverze}   (kontrola: {aMod} · {aInverze} mod 26 = 1)";
        }
        else if (textA == "")
        {
            textBlockInverze.Text = "";
        }
        else
        {
            textBlockInverze.Foreground = BarvaChyba;
            textBlockInverze.Text = "a musí být celé číslo nesoudělné s 26 → inverze neexistuje";
        }

        if (aOk && bOk)
            ZobrazAbecedy(a, b);
        else
            SkryjSifrovouAbecedu();
    }

    private void ButtonSifruj_Click(object? sender, RoutedEventArgs e)
    {
        string otevreny = textBoxOtevrenyText.Text ?? "";
        int a, b;
        string sifrovany;
        try
        {
            (a, b) = Sifra.NactiKlic(textBoxKlicA.Text ?? "", textBoxKlicB.Text ?? "");
            sifrovany = Sifra.Sifruj(otevreny, a, b);
        }
        catch (ChybaVstupuException chyba)
        {
            ZobrazChybu(chyba.Message);
            return;
        }

        posledniRezim = "sifrovani";
        textBlockFiltrovanyNadpis.Text = "Vyfiltrovaný text  (bez diakritiky, velká písmena, bez speciálních znaků)";
        textBlockPripravenyNadpis.Text = "Text vstupující do šifry  (mezera → XMEZERAX, číslice → XNULAX … XDEVETX)";
        textBlockVysledekNadpis.Text = "Zašifrovaná zpráva  (po pěticích)";
        textBoxFiltrovany.Text = Sifra.FiltrujText(otevreny);
        textBoxPripraveny.Text = Sifra.PripravText(otevreny);
        textBoxVysledek.Text = sifrovany;
        ZobrazAbecedy(a, b);

        string zprava = $"Zašifrováno klíčem a = {a}, b = {b}  ({sifrovany.Replace(" ", "").Length} znaků).";
        var vynechane = Sifra.VynechaneZnaky(otevreny);
        if (vynechane.Count > 0)
            zprava += "  Vynechané znaky: " + string.Join(" ", vynechane);
        ZobrazInfo(zprava);
    }

    private void ButtonDesifruj_Click(object? sender, RoutedEventArgs e)
    {
        string sifrovany = textBoxSifrovanyText.Text ?? "";
        int a, b;
        string otevreny;
        try
        {
            (a, b) = Sifra.NactiKlic(textBoxKlicA.Text ?? "", textBoxKlicB.Text ?? "");
            otevreny = Sifra.Desifruj(sifrovany, a, b);
        }
        catch (ChybaVstupuException chyba)
        {
            ZobrazChybu(chyba.Message);
            return;
        }

        posledniRezim = "desifrovani";
        textBlockFiltrovanyNadpis.Text = "Šifrový text bez mezer";
        textBlockPripravenyNadpis.Text = "Dešifrováno před obnovením mezer a číslic";
        textBlockVysledekNadpis.Text = "Dešifrovaná zpráva";
        textBoxFiltrovany.Text = string.Concat(sifrovany.Split()).ToUpperInvariant();
        textBoxPripraveny.Text = Sifra.DesifrujSeZnackami(sifrovany, a, b);
        textBoxVysledek.Text = otevreny;
        ZobrazAbecedy(a, b);
        ZobrazInfo($"Dešifrováno klíčem a = {a}, b = {b}  (a⁻¹ = {Sifra.ModularniInverze(a)}).");
    }

    private async void ButtonKopirovat_Click(object? sender, RoutedEventArgs e)
    {
        string vysledek = textBoxVysledek.Text ?? "";
        if (vysledek == "")
        {
            ZobrazChybu("Není co kopírovat.");
            return;
        }
        var schranka = TopLevel.GetTopLevel(this)?.Clipboard;
        if (schranka is null)
        {
            ZobrazChybu("Schránka není dostupná.");
            return;
        }
        await schranka.SetTextAsync(vysledek);
        ZobrazInfo("Výsledek zkopírován do schránky.");
    }

    private void ButtonPrenest_Click(object? sender, RoutedEventArgs e)
    {
        if (posledniRezim != "sifrovani")
        {
            ZobrazChybu("Nejdřív text zašifrujte.");
            return;
        }
        textBoxSifrovanyText.Text = textBoxVysledek.Text;
        ZobrazInfo("Šifrový text přenesen do pole pro dešifrování.");
    }

    private void ButtonVymazat_Click(object? sender, RoutedEventArgs e)
    {
        textBoxOtevrenyText.Text = "";
        textBoxSifrovanyText.Text = "";
        VymazVysledky();
        textBlockStav.Text = "";
    }

    private void VymazVysledky()
    {
        posledniRezim = null;
        textBlockFiltrovanyNadpis.Text = "Vyfiltrovaný text";
        textBlockPripravenyNadpis.Text = "Text vstupující do šifry";
        textBlockVysledekNadpis.Text = "Zpráva";
        textBoxFiltrovany.Text = "";
        textBoxPripraveny.Text = "";
        textBoxVysledek.Text = "";
    }
}
