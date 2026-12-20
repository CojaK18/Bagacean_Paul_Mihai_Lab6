# Biblioteca · Laboratorul 5

Aplicație ASP.NET Core Razor Pages pentru administrarea cărților, autorilor și editurilor. Proiect realizat de Bagacean Paul Mihai.

## Pornire pe Windows

Instalează SDK-ul .NET 10 și SQL Server Express LocalDB. Deschide soluția `Bagacean_Paul_Mihai_Lab6.sln` în Visual Studio și pornește proiectul cu Ctrl+F5. Din terminal, în directorul proiectului, poți folosi și comenzile următoare.

```powershell
dotnet restore
dotnet run --urls http://localhost:5145
```

Deschide [catalogul](http://localhost:5145/Books). La prima rulare, Entity Framework Core creează baza de date `Bagacean_Paul_Mihai_Lab6` pe instanța `(localdb)\MSSQLLocalDB` și aplică automat migrările. Pentru altă instanță SQL Server, configurează variabila de mediu `ConnectionStrings__Library` înainte de pornire.

## Verificarea laboratorului 5

1. Alege **Înregistrare** și completează numele, e-mailul și parola. Confirmă contul pe pagina următoare și autentifică-te.
2. În **Membri** verifică profilul creat automat. Poți consulta și edita profiluri. E-mailul rămâne legat de cont.
3. În **Împrumuturi** adaugă un împrumut. Alege membrul după nume și cartea după titlu și autor. Stabilește data returnării.
4. Editează împrumutul și verifică selecțiile. În **Detalii** și **Șterge** se văd numele membrului, titlul, autorul și data returnării.

Aplicația este destinată rulării locale cu date fictive. Confirmarea locală simulează pasul de confirmare a e-mailului și nu verifică deținerea adresei. Membrii autentificați pot administra profilurile și împrumuturile în acest laborator.

Cele două contexte folosesc aceeași bază de date. Migrarea Borrowings aparține LibraryContext, iar CreateIdentity aparține LibraryIdentityContext. Înregistrarea salvează contul și profilul într-o singură tranzacție.
