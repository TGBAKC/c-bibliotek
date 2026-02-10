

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
## 🤖 Bruk av AI
Jeg har brukt ChatGPT som støtte underveis til:
- å forstå kravspesifikasjonen og planlegge klassestruktur (Media/Bruker/Utlån/Bibliotek)
- å få forklaringer på OOP-konsepter (arv, abstraksjon, innkapsling)
- å feilsøke kompilasjonsfeil og forbedre logikk i metoder (lån/innlevering)
- å formulere README og enkel meny i Program.cs

All kode er skrevet, gjennomgått og testet av meg, og jeg kan forklare løsningene jeg har valgt.

## 🔐 Tilgangskontroll
Kun brukere av typen `Ansatt` kan legge til nye medier i systemet.  
Dette kontrolleres i `Bibliotek.LeggTilMedia()` ved bruk av typesjekk:

```csharp
if (bruker is not Ansatt)
