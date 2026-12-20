# Biblioteca · Laboratorul 6

Aplicație ASP.NET Core Razor Pages pentru administrarea cărților, autorilor și editurilor. Proiect realizat de Bagacean Paul Mihai.

## Pornire pe Windows

Instalează SDK-ul .NET 10 și SQL Server Express LocalDB. La prima pornire, folosește terminalul în directorul proiectului pentru a crea cele două conturi de laborator.

```powershell
dotnet restore
dotnet run -- --urls http://localhost:5146 --demo-accounts
```

Deschide [catalogul](http://localhost:5146/Books). La prima rulare, Entity Framework Core creează baza de date `Bagacean_Paul_Mihai_Lab6` pe instanța `(localdb)\MSSQLLocalDB` și aplică automat migrările. Pentru altă instanță SQL Server, configurează variabila de mediu `ConnectionStrings__Library` înainte de pornire.

## Conturi locale și acces

Opțiunea `--demo-accounts` creează conturile locale din enunț și afișează parolele aleatorii o singură dată în terminal. Păstrează-le local. Conturile existente își păstrează parola și rolul. La pornirile următoare poți omite opțiunea sau poți deschide soluția în Visual Studio. Aplicația este pentru teste locale cu date fictive. Confirmarea locală la înregistrare nu verifică deținerea adresei și nu trimite e-mailuri.

| Acces | Funcții |
| --- | --- |
| Vizitator | Catalog, căutare, sortare, detalii și consultarea autorilor |
| User · ion.popescu@gmail.com | În plus, consultarea propriilor împrumuturi |
| Admin · admin@gmail.com | Gestionarea cărților, autorilor, membrilor, împrumuturilor, editurilor și categoriilor |

Înregistrările noi primesc rolul User. Paginile sunt protejate pe server inclusiv la accesarea directă prin URL. E-mailul membrului nu se poate modifica prin formular.

## Verificarea laboratorului 6

1. Deschide catalogul fără autentificare. Încearcă apoi să accesezi `/Publishers`, `/Members` sau `/Categories` ca User și ca Admin.
2. Cu rolul Admin, creează un împrumut pentru Ion Popescu. Autentifică-te ca Ion și verifică lista proprie.
3. Încearcă titluri de 2, 3 și 151 de caractere. Titlul este obligatoriu și acceptă 3–150 de caractere. Prețul acceptă valori între 0,01 și 500 lei cu cel mult două zecimale.
4. La editarea unui membru verifică numele și prenumele de 3–30 de caractere cu inițială mare, adresa de maximum 70 de caractere și telefonul opțional de 10 cifre cu prima cifră 0. Exemple valide sunt 0722-123-123, 0722.123.123, 0722 123 123 și 0722123123.
