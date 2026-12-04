# Afinní šifra

Úloha č. 1 z kryptologie. Program šifruje a dešifruje text afinní šifrou:

ŠT = (a * OT + b) mod 26

Napsáno v C# (.NET 8), GUI je v Avalonii, takže to jde spustit na Windows i na Macu.

## Spuštění

Je potřeba mít nainstalované .NET SDK 8 nebo novější.

```
cd AfinniSifra
dotnet run
```

Ve Visual Studiu stačí otevřít `AfinniSifra.sln` a spustit (F5).

## Soubory

- `AfinniSifra/Sifra.cs` - samotná šifra (filtrace textu, šifrování, dešifrování)
- `AfinniSifra/MainWindow.axaml` - vzhled okna
- `AfinniSifra/MainWindow.axaml.cs` - obsluha tlačítek a výpisy
- `AfinniSifra/App.axaml`, `Program.cs` - spuštění aplikace

## Jak to funguje

Šifrování (`Sifruj`):
1. Z textu se odstraní diakritika, převede se na velká písmena a vyhodí se speciální znaky.
2. Mezera se nahradí `XMEZERAX`, číslice slovem (`5` = `XPETX`, `0` = `XNULAX` atd.).
3. Každé písmeno se převede na číslo 0-25 a spočítá se (a * OT + b) mod 26.
4. Výsledek se rozdělí po pěticích.

Dešifrování (`Desifruj`) je samostatná funkce:
1. Najde se inverze k a (číslo x, pro které a * x mod 26 = 1).
2. Pro každé písmeno se spočítá a^-1 * (ŠT - b) mod 26.
3. Značky `XMEZERAX`, `XPETX` atd. se převedou zpátky na mezery a číslice.

Klíč a musí být nesoudělný s 26, jinak k němu neexistuje inverze a šifra nejde dešifrovat. Povolené hodnoty a jsou 1, 3, 5, 7, 9, 11, 15, 17, 19, 21, 23, 25.

Operátor `%` v C# vrací pro záporná čísla záporný výsledek, proto je v kódu vlastní funkce `Mod`.

Příklad pro a = 3, b = 5:

```
Vstup:        Ahoj Pepo, sejdeme se v 5 u mostu.
Vyfiltrováno: AHOJ PEPO SEJDEME SE V 5 U MOSTU
Zašifrováno:  FAVGW PRCRE FWYRY VWPRC REFWH ...
Dešifrováno:  AHOJ PEPO SEJDEME SE V 5 U MOSTU
```
