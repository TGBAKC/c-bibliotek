

# Biblioteksystem – Konsollapplikasjon (C#)

## 📚 Prosjektbeskrivelse
Dette prosjektet er en konsollbasert biblioteksystem-applikasjon utviklet i C#.  
Systemet simulerer grunnleggende funksjonalitet i et moderne bibliotek og demonstrerer bruk av objektorienterte prinsipper som arv, abstraksjon, innkapsling og enkel tilgangskontroll.

Applikasjonen håndterer ulike typer medier (bøker m.m.), forskjellige brukerroller (medlem og ansatt), samt utlån og innlevering av medier med frister.

---

## 🎯 Funksjonalitet
- Registrere nye brukere (medlem)
- Legge til nye medier (kun ansatte)
- Vise tilgjengelige medier
- Låne medier
- Levere inn medier
- Vise aktive utlån for en bruker
- Enkel menybasert navigasjon i konsoll

---

## 🧱 Klassenes struktur

### Media (abstrakt)
- `Tittel`
- `MediaID` (autogenerert)
- `Publiseringsår`
- `ErUtlånt`
- `LånePeriodeDager`
- Abstrakt metode: `VisInfo()`

**Arvede klasser:**
- `Bok`
- `Lydbok`
- `EBok`
- `Tidsskrift`

---

### Bruker (abstrakt)
- `BrukerID` (autogenerert)
- `Navn`
- `Epost`
- `UtlånteMedier`
- Abstrakt metode: `KanLåne()`

**Arvede klasser:**
- `Medlem` (maks 5 utlån)
- `Ansatt` (maks 10 utlån + kan legge til media)

---

### Bibliotek
- `MedieRegister`
- `BrukerRegister`
- `UtlånsHistorikk`

**Viktige metoder:**
- `LeggTilMedia(Media, Bruker)`
- `RegistrerBruker(Bruker)`
- `LånMedia(string mediaID, string brukerID)`
- `LeverInnMedia(string mediaID, string brukerID)`
- `VisTilgjengeligeMedier()`
- `VisMineUtlån(string brukerID)`

---

### Utlån
- `UtlånsID`
- `Media`
- `Bruker`
- `UtlånsDato`
- `ForventetInnleveringsDato`
- `InnlevertDato`
- `ErForsinket()`

---
## 🧠 AI-prompts brukt

Under utviklingen brukte jeg ChatGPT som støtteverktøy.  
Eksempler på prompts jeg brukte:

- "Hvordan implementere arv og abstraksjon i et biblioteksystem i C#?"
- "Forklar forskjellen mellom abstract class og interface."
- "Hvordan håndtere utlån og innlevering i et objektorientert system?"
- "Hvordan strukturere en konsollmeny i C#?"
- "Forklar encapsulation i C# med eksempel."
- "Hvordan validere input med int.TryParse?"

ChatGPT ble brukt som læringsstøtte og feilsøkingsverktøy.  
All kode er forstått, tilpasset og testet av meg selv.


## 🔐 Tilgangskontroll
Kun brukere av typen `Ansatt` kan legge til nye medier i systemet.  
Dette kontrolleres i `Bibliotek.LeggTilMedia()` ved bruk av typesjekk:

```csharp
if (bruker is not Ansatt)
