# Afinní šifra – úloha č. 1 (C#)

Desktopová aplikace v **C# (.NET) a Avalonia UI**. Stejný kód běží na **macOS i Windows** (i na Linuxu).

## Co je potřeba nainstalovat

**.NET SDK** (stačí verze 8 nebo novější, doporučuju aktuální .NET 10): <https://dotnet.microsoft.com/download>

- **Mac:** instalátor `.pkg`. Na Macu s čipem M1–M4 vyber **Arm64**, na starším Intel Macu **x64**.
- **Windows:** instalátor `.exe` (x64). Pokud máš Visual Studio s „.NET desktop development“, SDK už je nainstalované.

Ověření v Terminálu: `dotnet --version`

Editor podle počítače:
- **Mac:** VS Code s rozšířením **C# Dev Kit** (a volitelně **Avalonia for VS Code** pro náhled okna), nebo JetBrains **Rider** (pro studenty zdarma).
- **Windows:** Visual Studio 2022/2026 (otevři `AfinniSifra.sln`), nebo VS Code/Rider jako na Macu.

## Spuštění

V Terminálu ve složce projektu:

```bash
cd AfinniSifra
dotnet run
```

Při prvním spuštění se stáhnou knihovny Avalonia, chvíli to trvá. Ve Visual Studiu nebo Rideru stačí otevřít `AfinniSifra.sln` a dát **Run** (F5).

Testy (z hlavní složky, kde je `.sln`): `dotnet test`

## Soubory

| Soubor | Obsah |
|---|---|
| `AfinniSifra/Sifra.cs` | samotná šifra bez GUI: filtrace, `Sifruj()`, `Desifruj()`, inverze |
| `AfinniSifra/MainWindow.axaml` | vzhled okna (XAML) |
| `AfinniSifra/MainWindow.axaml.cs` | obsluha okna: tlačítka, výpisy, kontrola klíče při psaní |
| `AfinniSifra/App.axaml(.cs)`, `Program.cs` | spuštění aplikace (standardní kostra Avalonie) |
| `AfinniSifra.Tests/SifraTests.cs` | automatické testy logiky (xUnit) |

## Jak to funguje

**Šifrování** `Sifra.Sifruj(text, a, b)`
1. `FiltrujText`: odstraní diakritiku (č → C), převede text na velká písmena, vyhodí speciální znaky. Mezery zůstanou přesně tam, kde byly, i když jich je víc za sebou.
2. `NahradMezeryACisla`: mezera → `XMEZERAX`, číslice → slovo (`5` → `XPETX`, `0` → `XNULAX` …).
3. Každé písmeno převede na číslo 0–25 a spočítá `(a · OT + b) mod 26`.
4. Výsledek rozdělí po pěticích: `FAVGW PRCRE …`

**Dešifrování** `Sifra.Desifruj(text, a, b)` funguje samostatně, na šifrování nijak nezávisí.
1. Spočítá inverzi `a⁻¹` rozšířeným Eukleidovým algoritmem. Platí `a · a⁻¹ mod 26 = 1`.
2. Odstraní mezery mezi pěticemi a zkontroluje, že zbyla jen písmena A–Z.
3. Pro každé písmeno spočítá `a⁻¹ · (ŠT − b) mod 26`.
4. Značky `XMEZERAX`, `XPETX` … převede zpět na mezery a číslice.

**Proč musí být a nesoudělné s 26?** Jinak by se dvě různá písmena zašifrovala na stejné písmeno a šifra by nešla jednoznačně dešifrovat. Například pro a = 2, b = 0 se A i N zašifrují na A. Matematicky k takovému a neexistuje inverze modulo 26. Přípustná a jsou 1, 3, 5, 7, 9, 11, 15, 17, 19, 21, 23, 25. Číslo a = 1 je platné, ale výsledkem je obyčejná Caesarova šifra.

**Pozor na `%` v C#:** pro záporná čísla vrací záporný výsledek (`-3 % 26 = -3`). Při dešifrování `(ŠT − b)` záporné vyjde často, proto kód používá vlastní funkci `Sifra.Mod()`, která vrací vždy 0–25.

**Klíč** může být i větší než 25 nebo záporný, počítá se modulo 26 (a = 29 je totéž co a = 3).

## Příklad (a = 3, b = 5)

```
Otevřený text:    Ahoj Pepo, sejdeme se v 5 u mostu.
Vyfiltrovaný:     AHOJ PEPO SEJDEME SE V 5 U MOSTU
Do šifry:         AHOJXMEZERAXPEPOXMEZERAX…XMEZERAXXPETXXMEZERAXUXMEZERAXMOSTU
Abeceda:          ABCDEFGHIJKLMNOPQRSTUVWXYZ
Šifrová abeceda:  FILORUXADGJMPSVYBEHKNQTWZC
Šifrový text:     FAVGW PRCRE FWYRY VWPRC REFWH …
Dešifrováno:      AHOJ PEPO SEJDEME SE V 5 U MOSTU
```

## Omezení

Kdyby otevřený text sám obsahoval přesně slovo `XMEZERAX` nebo `XPETX`, po dešifrování se z něj stane mezera nebo číslice. Tuhle slabinu má každé řešení se značkami ze zadání.
