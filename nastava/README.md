# Kod s vježbi

Kod s vježbi iz Razvoja softvera I, 2026/27, po sedmicama. Prezentacije i primjeri su na [adil-fit-ba.github.io/rs1-2026-27](https://adil-fit-ba.github.io/rs1-2026-27/).

| Folder | Sadržaj |
|---|---|
| [`V04/rjesenje/MojaApp/`](V04/rjesenje/MojaApp/) | MojaApp nakon vježbi 4: CQRS s MediatR 12.5.0, FluentValidation 12.2.0 i `GlobalExceptionHandler` (ASP.NET Core Web API, .NET 8). Opis foldera i veza sa starterom su u [`README.md`](V04/rjesenje/MojaApp/README.md). |
| [`V05/rjesenje-clean-architecture/MojaApp/`](V05/rjesenje-clean-architecture/MojaApp/) | MojaApp nakon prvog dijela vježbi 5: rješenje V04 podijeljeno na četiri projekta (Domain, Application, Infrastructure, API), svi kontroleri kroz MediatR. Model i baza podataka su isti kao u V04: migracije su samo premještene u Infrastructure. Postupak je u mini-prezentaciji [„Postojeći projekat na Clean Architecture“](https://adil-fit-ba.github.io/rs1-2026-27/vjezbe-05/v05-postojeci-projekat-na-clean-architecture.html). |
| [`V05/rjesenje/MojaApp/`](V05/rjesenje/MojaApp/) | MojaApp nakon vježbi 5: Clean Architecture u četiri projekta (Domain, Application, Infrastructure, API), `BaseEntity`, soft delete i globalni query filter. Opis je u [`README.md`](V05/rjesenje/MojaApp/README.md). |
| [`V06/pocetni/Market.Backend/`](V06/pocetni/Market.Backend/) | Početni kod za vježbe 6: backend početnog projekta (Market) na .NET 8, s bazom podataka `Market_V06` na LocalDB-u. Pokretanje, demonstracijski računi, testovi i migracije su u [`README.md`](V06/pocetni/Market.Backend/README.md). Isti kod je kao ZIP na stranici s materijalima. |
| [`V07/pocetni/Market.Backend/`](V07/pocetni/Market.Backend/) | Početni kod za vježbe 7: početni kod V06 uz roditelja paketa proizvoda (`ProductBundleEntity`), migraciju `ProductBundles` i `GET /ProductBundles`, s bazom podataka `Market_V07`. Zadatak (stavke paketa, `POST`, dodatno `PUT`) opisan je na [stranici zadatka](https://adil-fit-ba.github.io/rs1-2026-27/vjezbe-07/v07-paket-proizvoda.html). Isti kod je kao ZIP na stranici s materijalima. |

Početni kod za vježbe 4 je rješenje vježbi 3 (ZIP na stranici s materijalima). Rješenje koristi istu bazu podataka i iste migracije kao V03; connection string `Main` je u `appsettings.json`.

Početni kod za vježbe 5 je rješenje vježbi 4. Rješenje V05 koristi novu bazu podataka `MojaApp_V05`: početna migracija `Pocetna` se primjenjuje pri pokretanju aplikacije.

Početni kod za vježbe 6 nije nastavak MojaApp-a: to je backend početnog projekta za projektni zadatak (folder `starter/`), pripremljen na .NET 8 za vježbe. Baza podataka `Market_V06` se kreira i migrira pri prvom pokretanju.
