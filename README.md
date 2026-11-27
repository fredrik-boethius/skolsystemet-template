# Skolsystemet

Ett skolsystem som du bygger vidare på i labb L01–L08: först en konsolapp, sedan ett API (L04) och ett webbgränssnitt med Razor Pages (L05). Domänbiblioteket `School.Domain` används hela vägen.

## Kom igång

Du behöver .NET 10 SDK.

```bash
dotnet build
dotnet test          # testerna går inte igenom förrän du har gjort issue 2–4
dotnet run --project src/School.Console
```

## Struktur

```
src/School.Domain/          domänbiblioteket: Student, SchoolClass, IRepository<T> …
src/School.Console/         konsolappen
tests/School.Domain.Tests/  givna tester + dina egna
REFLEKTION.md               designbeslut, estimat och AI-logg
```

Ordval: *skolklass* betyder en klass med elever (`SchoolClass`), och *klass* betyder en klass i C#.

Givna delar som du inte behöver ändra: `IEntity`, `StudentStatus`, `StudentAddedEventArgs` och kontraktet `IRepository<T>`.

## Kodstil

`.editorconfig` håller koden enhetlig. Editorn visar reglerna medan du skriver, och `dotnet build` varnar när någon bryts:

- Alltid `{ }`, även runt en enda rad efter `if`, `for`, `foreach` och `while`.
- Formatering: `{` och `}` på egna rader och en sats per rad, alltså inte `if (x) { a(); return; }` på en rad.
- Filscopade namespaces: `namespace School.Domain;`
- Inga oanvända `using`.
- Namngivning: interface börjar med `I`, privata fält heter `_camelCase`.
- Fält som bara sätts i konstruktorn ska vara `readonly`.
- `var` föreslås (bara förslag, ingen varning).
- Testnamn skrivs på engelska som `Metod_Scenario_FörväntatResultat`, t.ex. `AddStudent_SameStudentTwice_ReturnsFalse` ([Microsofts riktlinjer för enhetstester](https://learn.microsoft.com/dotnet/core/testing/unit-testing-best-practices)).

De flesta varningar fixas automatiskt med `dotnet format`. Lokalt är det bara varningar, men i CI räknas varje varning som fel och PR:en blir röd. Bygg därför utan varningar innan du öppnar en pull request.

## Arbetssätt i varje labb

1. Veckans uppgifter finns som issues i det här repot. Sätt ett estimat på varje issue innan du börjar.
2. Arbeta på en gren per labb: `lab-01`, `lab-02` …
3. Öppna en pull request mot `main` som länkar veckans issues (`Closes #2`). Fyll i checklistan.
4. Granska din egen PR med granskningsdelen i PR-mallen och merga när CI är grön. Från L04 granskas PR:en av en klasskamrat i din granskningsgrupp och mergas först när den är godkänd.
5. Efter merge: tagga labben, t.ex. `git tag lab1 && git push origin lab1`. Taggen är din inlämning.

## AI i kursen

AI-stöd är tillåtet, men:

- Du äger koden och ska kunna förklara varje rad.
- Klistra aldrig in hemligheter, nycklar eller personuppgifter i en AI-tjänst.
- Allt AI-stöd dokumenteras i AI-loggen i `REFLEKTION.md`.
