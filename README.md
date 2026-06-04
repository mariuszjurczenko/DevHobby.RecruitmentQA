# 10 pytań rekrutacyjnych Junior .NET Developer

**Wzorcowe odpowiedzi z kodem i testami xUnit**

[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![C# 14](https://img.shields.io/badge/C%23-14-239120?logo=csharp)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![xUnit](https://img.shields.io/badge/Tests-xUnit-blue)](https://xunit.net/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

> 🎬 Materiał towarzyszący do odcinka na kanale **[dev-hobby.pl](https://dev-hobby.pl/)** · [@mariuszjurczenko](https://www.youtube.com/@mariuszjurczenko)

---

## O projekcie

To repozytorium zawiera **kompletne, kompilujące się** odpowiedzi na 10 najczęstszych pytań rekrutacyjnych na stanowisko Junior .NET Developer. Każde pytanie ma:

- ❌ **Złą odpowiedź** — to, co mówi większość Juniorów (technicznie poprawne, ale niepełne)
- ✅ **Wzorcową odpowiedź** — kod, który rekruter chce zobaczyć
- 🧪 **Testy xUnit** — dowód, że wzorcowy kod działa

## Pytania

| # | Temat | Plik | Poziom |
|:-:|-------|------|:------:|
| 01 | Interface vs Abstract class | `Q01_InterfaceVsAbstract.cs` | Junior/Mid |
| 02 | Dependency Injection + czasy życia | `Q02_DependencyInjection.cs` | Junior |
| 03 | Record vs Class — value semantics | `Q03_RecordVsClass.cs` | Junior/Mid |
| 04 | async/await + ConfigureAwait(false) | `Q04_AsyncAwait.cs` | Mid |
| 05 | LINQ + lazy evaluation | `Q05_LinqLazy.cs` | Junior |
| 06 | Value types vs Reference types | `Q06_ValueVsReference.cs` | Junior |
| 07 | Generics + constraints | `Q07_Generics.cs` | Junior/Mid |
| 08 | Wyjątki vs kody błędów | `Q08_Exceptions.cs` | Mid |
| 09 | IDisposable + using | `Q09_IDisposable.cs` | Junior |
| 10 | SRP — przykład złamania | `Q10_SRP.cs` | Junior/Mid |

## Struktura projektu

```
RecruitmentQA.sln
│
├── src/                          # Kod wzorcowych odpowiedzi
│   ├── Q01_InterfaceVsAbstract.cs
│   ├── Q02_DependencyInjection.cs
│   ├── Q03_RecordVsClass.cs
│   ├── Q04_AsyncAwait.cs
│   ├── Q05_LinqLazy.cs
│   ├── Q06_ValueVsReference.cs
│   ├── Q07_Generics.cs
│   ├── QQ08_Exceptions.cs
│   ├── Q09_IDisposable.cs
│   ├── Q10_SRP.cs
│   └── RecruitmentQA.csproj
│
└── tests/                        # Testy xUnit
    └── RecruitmentQATests.cs
```

## Szybki start

### Wymagania

- [.NET SDK](https://dotnet.microsoft.com/download) w wersji 10.0 lub nowszej

### Uruchomienie testów

```bash
git clone https://github.com/mariuszjurczenko/RecruitmentQA.git
cd RecruitmentQA
dotnet test
```

Wszystkie testy powinny być zielone:

```
Passed!  - Failed: 0, Passed: 22, Skipped: 0
```

### Otwieranie w Visual Studio

1. Otwórz `RecruitmentQA.sln`
2. `Ctrl+R, A` — uruchom wszystkie testy
3. Przeglądaj pliki `Q01`–`Q10` w kolejności

## Co testujemy

| Test | Co sprawdza | Pytanie |
|------|-------------|:-------:|
| `SmtpEmailService_Implements_IEmailService` | Wymienność implementacji interfejsu | Q01 |
| `UserRepository_InheritsFrom_BaseRepository` | Dziedziczenie + override w abstract class | Q01 |
| `OrderService_PlaceOrder_SavesAndSendsEmail` | DI w akcji — test bez bazy i SMTP | Q02 |
| `OrderService_NegativeAmount_ThrowsArgumentException` | Walidacja w serwisie z DI | Q02 |
| `Record_ValueEquality_TwoIdenticalRecordsAreEqual` | Value semantics — `==`, `Equals`, `GetHashCode` | Q03 |
| `Record_WithExpression_CreatesNewInstanceWithChange` | Immutability + `with` expression | Q03 |
| `Money_Add_SameCurrency_ReturnsSum` | Value Object z walidacją | Q03 |
| `Stack_Push_Pop_ReturnsLastItem` | Generic `Stack<T>` działa z `int` | Q07 |
| `Stack_WorksWithStrings` | Ten sam `Stack<T>` działa z `string` | Q07 |
| `Result_Map_TransformsValue` | Łańcuchowanie operacji na `Result<T>` | Q07 |
| `OrderNotFoundException_ContainsOrderId` | Własne wyjątki z kontekstem domenowym | Q08 |
| `DatabaseConnection_AfterDispose_ThrowsObjectDisposed` | `ObjectDisposedException` po `Dispose()` | Q09 |
| `Register_ValidUser_SavesAndSendsEmail` | SRP — każda klasa ma jedną odpowiedzialność | Q10 |
| `Register_DuplicateUser_ThrowsInvalidOperation` | Reguła biznesowa — duplikat użytkownika | Q10 |

## Kluczowe wzorce i koncepcje

```
Q01  Interface = KONTRAKT ("mogę to zrobić")
     Abstract  = SZKIELET ("jestem tym")

Q02  DI odwraca zależności: "znam interfejs, dostaję implementację z zewnątrz"
     Transient → nowa instancja per resolve
     Scoped    → jedna instancja per HTTP request
     Singleton → jedna instancja per aplikacja (thread-safe!)

Q03  Record = dane (value semantics, Equals/GetHashCode auto)
     Class  = zachowanie (tożsamość przez referencję)

Q04  await zwalnia wątek → nie blokuje, pozwala obsłużyć więcej requestów
     ConfigureAwait(false) → nie wracaj na oryginalny kontekst (biblioteki)
     Nigdy async void → łyka wyjątki

Q05  LINQ jest leniwy → zapytanie to definicja, nie wykonanie
     ToList() = materializacja → unikaj multiple enumeration

Q06  Value type → kopia wartości, każda zmienna niezależna
     Reference type → kopia referencji, wiele zmiennych → jeden obiekt

Q07  Generics → jeden kod, wiele typów, zero duplikacji, pełne type safety
     Constraints → mówią kompilatorowi co T potrafi

Q08  Wyjątki → dla bugów i naruszeń kontraktu
     null / Result / TryGet → dla normalnych stanów biznesowych

Q09  IDisposable → zwalnianie zasobów niezarządzanych (pliki, DB, sockety)
     using → gwarantuje Dispose() nawet gdy wyjątek

Q10  SRP → jeden powód do zmiany = jeden aktor
     Sprawdź: "kto zmienia tę klasę?" → >1 odpowiedź = SRP złamane
```

## Powiązane materiały

- 🗺️ [Darmowa roadmapa Junior .NET Developer](https://dev-hobby.pl/) — 12 kroków od podstaw C# do pierwszej pracy
- 🎓 [7 dni bezpłatnego dostępu do kursów](https://dev-hobby.pl/net-developer/#membership)
- 🎬 [Kanał YouTube — @mariuszjurczenko](https://www.youtube.com/@mariuszjurczenko)

## Technologie

- **C# 14** — primary constructors, collection expressions
- **.NET 10** — LTS, najnowszy stabilny framework
- **xUnit 2.9** — testy jednostkowe

## Licencja

MIT — używaj, ucz się, dziel się.

---

<p align="center">
  Zbudowane z ❤️ przez <a href="https://dev-hobby.pl/">dev-hobby.pl</a>
</p>
