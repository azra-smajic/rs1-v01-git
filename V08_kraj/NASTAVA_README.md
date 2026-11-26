# Početni projekt: nema Order/OrderItem

## Nastavna verzija projekta: ORDER (3 x 45 min)

Ovo je zaseban nastavni fork izvornog Market.Backend projekta. Izvorni projekt nije mijenjan.

**VAŽNO – baza:** Originalna migracija `Init` je prečišćena (nema Orders/OrderItems).
Za ovu nastavnu verziju obavezno upotrijebite NOVU, praznu bazu. Ne pokrećite je nad
postojećom bazom na kojoj je ranija `Init` migracija već izvršena, jer bi nastala
neusklađenost historije migracija i stvarne strukture baze.

**Environment:** ASP.NET Core Web API, SQL Server LocalDB, .NET 8 SDK, EF Core 8.
Prije pokretanja provjeriti `ConnectionStrings:Main` / `ConnectionStrings__Main`.

**Korisni pozivi (iz foldera Market.Backend):**

```powershell
# In PowerShellu promijeniti 'Market_Order_Nastava' po potrebi
$env:ConnectionStrings__Main = 'Server=(localdb)\MSSQLLocalDB;Database=Market_Order_Nastava;Trusted_Connection=True;TrustServerCertificate=True;'
dotnet tool restore
dotnet restore
dotnet run --project Market.API --launch-profile https
```

Postojeća `Init` migracija je zadržana samo za ostale module. Narudžbe nisu seedovane.
Postojeći demo korisnici i proizvodi se i dalje seeduju; koristi Swagger login za token.

**UPOZORENJE o soft delete:** `DatabaseConfiguration.cs` pretvara EF `Deleted` u
`IsDeleted = true`, pa brisanje narudžbe nije fizički DELETE. Kod brisanja narudžbe
sa stavkama, EF Cascade ne uklanja automatski stavke jer se radi o soft delete.
Kasnije treba odabrati poslovnu politiku za soft delete povezanih stavki.

**Order API u ovoj fazi ne postoji.**
