# GreenWheels – VehicleRental

GreenWheels är en prototyp av ett IT-system för en fiktiv startup som hyr ut elcyklar och elscootrar från stationer i en stad. Kunder kan registrera sig, logga in, välja en station och hyra ett fordon. Administratörer kan lägga till, uppdatera och ta bort fordon i fordonsflottan. Lösningen är skriven i C# (.NET 8) och är indelad i lager: entiteter, datalager, affärslager och presentationslager.

## Motivering

Projektet gjordes som Laboration 2 i kursen *Objektorienterad systemutveckling 1* (HT 2024) vid Högskolan i Borås. Uppgiften var att utgå från en verksamhetsbeskrivning och designa och bygga ett objektorienterat system som ett körbart WinForms-program. Kodbasen skulle stämma väl överens med dokumentationen: user stories, domänmodell, användningsfall, sekvensdiagram och designklassdiagram. Dokumentationen finns i [Dokumentation.pdf](Dokumentation.pdf), och gruppens antaganden och designval i [Egna-antaganden.pdf](Egna-antaganden.pdf).

Enligt uppgiftens avgränsning implementeras inte betalningssystemet och underhållsmodulen. Systemet fokuserar på fordonsstatus, hyrprocessen och stationernas kapacitet.

### Om webbversionen (WebGUI)

Projektet programmerades i **WinformsGUI**. I efterhand har AI hjälpt till att översätta koden till **WebGUI**, en Blazor WebAssembly-version som körs i webbläsaren, så att projektet kan visas i en portfolio. WebGUI ingick därför **inte** i uppgiftens beskrivning och ramar. Den återanvänder lagren `BusinessLayer`, `DataLayer` och `Entities` utan ändringar och efterliknar WinForms-fönstrens layout och meddelanderutor.

## Funktioner

**Användare**
- Registrera konto. Lösenordet `admin` ger behörigheten Administratör, alla andra lösenord ger Kund (se [Egna-antaganden.pdf](Egna-antaganden.pdf)).
- Logga in med mejladress och lösenord, vilket skapar en session.

**Kund**
- Se alla stationer med antal fordon och antal tillgängliga fordon.
- Se fordonen vid en vald station.
- Starta en hyrning av ett tillgängligt fordon. Fordonet blir då upptaget.
- Avsluta hyrningen och se vad den kostade. Hyrningen sparas i hyreshistoriken.
- Visa personuppgifter och hyreshistorik.

**Administratör**
- Lista alla fordon.
- Lägga till fordon med typ, batterinivå (0–100), status och station.
- Uppdatera och ta bort fordon. Status `Laddning` eller `Trasig` gör fordonet otillgängligt.

**Övrigt**
- En databas i minnet (singleton) fylls med exempeldata: tre stationer, sex fordon och två användare.
- Tre gränssnitt delar samma affärslogik: WinForms, konsol och webb.

## Teknik och ramverk

**Byggt med:**
- C# och .NET 8 (`net8.0`, `net8.0-windows` för WinForms)
- Windows Forms (WinformsGUI)
- Konsolapplikation (PresentationLayer)
- Blazor WebAssembly 8.0.11 (WebGUI, `Microsoft.AspNetCore.Components.WebAssembly`)
- Databas i minnet (`DataLayer/Database.cs`)

**Testat med:**
- Projektet har inga automatiska tester.

## Arkitektur

```
WinformsGUI / PresentationLayer / WebGUI   (presentationslager)
                 │
           BusinessLayer                    (UserController, VehicleController, StationController)
                 │
             DataLayer                      (repositories + Database, singleton i minnet)
                 │
             Entities                       (User, Customer, Administrator, Vehicle, Station, Rental, Session)
```

## Kodstil

Ingen linter eller formatterare är konfigurerad. Koden följer vanliga C#-konventioner (PascalCase för publika medlemmar) och har XML-dokumentationskommentarer (`///`) på svenska. Senare commits följer [Conventional Commits](https://www.conventionalcommits.org/).

## Installation

1. Installera [.NET 8 SDK](https://dotnet.microsoft.com/download) eller senare.
2. Klona repot:
   ```
   git clone <repo-url>
   cd OOSU1-HT24-Grupp09-Labb2
   ```
3. Återställ beroenden:
   ```
   dotnet restore WebGUI
   ```
4. Starta det gränssnitt du vill köra:
   - **WinForms** (kräver Windows): `dotnet run --project WinformsGUI`, eller öppna `VehicleRental.sln` i Visual Studio och sätt WinformsGUI som startprojekt.
   - **Konsol:** `dotnet run --project PresentationLayer`
   - **Webb:** `dotnet run --project WebGUI` och öppna adressen som skrivs ut.

Ingen databas eller miljökonfiguration behövs, eftersom all data ligger i minnet och nollställs vid omstart.


## Användningsexempel

Testkonton i exempeldatan:

| Roll | Mejladress | Lösenord |
| --- | --- | --- |
| Administratör | `erik@gmail.com` | `admin` |
| Kund | `johan@gmail.com` | `banan123` |

**Hyra ett fordon som kund**
1. Klicka på *Logga in* och logga in som `johan@gmail.com`.
2. Klicka på *Hyra fordon*, markera *Soltorget Station* och klicka på *Välj station*.
3. Markera ett fordon med status *Tillgänglig* och klicka på *Hyr*.
4. Klicka på *Avsluta hyrning*. Kostnaden visas (i prototypen 10 kr per hyrd sekund).
5. Gå tillbaka till huvudmenyn och klicka på *Visa åkhistorik*.

**Hantera fordon som administratör**
1. Logga in som `erik@gmail.com`.
2. Klicka på *Lägga till fordon*, fyll i typ, batterinivå, status och station och klicka på *Lägg till fordon*.
3. Markera ett fordon i listan och klicka på *Uppdatera fordon* eller *Ta bort fordon*.

## Sidor i webbversionen

Projektet har inget HTTP-API. WebGUI är en statisk webbapp med följande sidor:

| Sökväg | Kräver inloggning | Motsvarar WinForms-formulär |
| --- | --- | --- |
| `/` | Nej | `StartMenu` |
| `/login` | Nej | `LoginMenu` |
| `/create-account` | Nej | `CreateAccountMenu` |
| `/customer` | Kund | `CustomerMainMenu` |
| `/customer/stations` | Kund | `StationMenu` |
| `/customer/station/{namn}` | Kund | `VehicleMenu` |
| `/admin` | Administratör | `AdminMainMenu` |
| `/admin/vehicle/new` | Administratör | `CreateVehicle` |
| `/admin/vehicle/{id}` | Administratör | `UpdateVehicle` |

## Miljövariabler

Projektet använder inga miljövariabler.

## Licens

Ingen licens anges i projektet.
