using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace AfinniSifra;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        buttonSifruj.Click += ButtonSifruj_Click;
        buttonDesifruj.Click += ButtonDesifruj_Click;

        textBoxAbeceda.Text = SMezerami(Sifra.Abeceda);
    }

    private static string SMezerami(string text) => string.Join(" ", text.ToCharArray());

    private void ButtonSifruj_Click(object? sender, RoutedEventArgs e)
    {
        string otevreny = textBoxOtevrenyText.Text ?? "";
        try
        {
            var (a, b) = Sifra.NactiKlic(textBoxKlicA.Text ?? "", textBoxKlicB.Text ?? "");
            textBoxVysledek.Text = Sifra.Sifruj(otevreny, a, b);
            textBoxSifrovaAbeceda.Text = SMezerami(Sifra.SifrovaAbeceda(a, b));
            textBoxFiltrovany.Text = Sifra.FiltrujText(otevreny);
            textBoxPripraveny.Text = Sifra.PripravText(otevreny);

            textBlockFiltrovanyNadpis.Text = "Vyfiltrovaný text (bez diakritiky a speciálních znaků):";
            textBlockPripravenyNadpis.Text = "Text vstupující do šifry (mezera = XMEZERAX, číslice = slovo):";
            textBlockVysledekNadpis.Text = "Zašifrovaná zpráva (po pěticích):";
            ZobrazStav("", false);
        }
        catch (ChybaVstupuException ex)
        {
            ZobrazStav(ex.Message, true);
        }
    }

    private void ButtonDesifruj_Click(object? sender, RoutedEventArgs e)
    {
        string sifrovany = textBoxSifrovanyText.Text ?? "";
        try
        {
            var (a, b) = Sifra.NactiKlic(textBoxKlicA.Text ?? "", textBoxKlicB.Text ?? "");
            textBoxVysledek.Text = Sifra.Desifruj(sifrovany, a, b);
            textBoxSifrovaAbeceda.Text = SMezerami(Sifra.SifrovaAbeceda(a, b));
            textBoxFiltrovany.Text = string.Concat(sifrovany.Split()).ToUpper();
            textBoxPripraveny.Text = Sifra.DesifrujSeZnackami(sifrovany, a, b);

            textBlockFiltrovanyNadpis.Text = "Zašifrovaný text bez mezer:";
            textBlockPripravenyNadpis.Text = "Dešifrováno před obnovením mezer a čísel:";
            textBlockVysledekNadpis.Text = "Dešifrovaná zpráva:";
            ZobrazStav("", false);
        }
        catch (ChybaVstupuException ex)
        {
            ZobrazStav(ex.Message, true);
        }
    }

    private void ZobrazStav(string zprava, bool chyba)
    {
        textBlockStav.Text = zprava;
        textBlockStav.Foreground = chyba ? Brushes.Red : Brushes.Black;
    }
}
