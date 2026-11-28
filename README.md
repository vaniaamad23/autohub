# AutoHub

A desktop marketplace for buying and selling cars and parts, built on a SQL Server database designed from scratch. Users can list vehicles, search active listings, make and accept offers, place orders and see a price valuation range for any listing.

The interesting part is the architecture: the same Windows Forms app can run its business logic two ways, through Entity Framework and LINQ or through stored procedures, and a factory decides which one to use at runtime. That made it easy to compare the two approaches on the same features.

## What is in the database

- **25 tables** covering users, vehicles, model years, listings, offers, orders, payments, parts and appraisals
- **5 stored procedures**, for example `sp_CreateOrder` (a transaction that checks inventory) and `sp_GetValuationRange` (min, median and max price from price history using a CTE)
- **5 triggers, 4 views, 6 functions and 11 indexes**
- A seed script that generates realistic test data

See [`docs/sql_features.md`](docs/sql_features.md) for what each feature does and where the app uses it.

## Architecture

```
Forms (UI)  ->  IBusinessLogic  <-  BusinessLogicFactory
                     |
          +----------+-----------+
          |                      |
   LINQBusinessLogic       SPBusinessLogic
   (Entity Framework)      (stored procedures)
          |                      |
          +------ AutoHubDB (SQL Server) ------+
```

| Folder | Contents |
| --- | --- |
| `AutoHubApp/Forms` | Main, listing, search, user and vehicle screens |
| `AutoHubApp/Interfaces`, `Factory` | The shared business logic interface and the factory that picks an implementation |
| `AutoHubApp/BLL_LINQ`, `BLL_SP` | The two implementations |
| `AutoHubApp/Models`, `Data` | Entity classes and the EF database context |
| `database/` | `schema.sql` creates the database, `seed_data.sql` fills it |

## Run it

1. In SQL Server (LocalDB works), run `database/schema.sql`, then `database/seed_data.sql`.
2. Open `database.sln` in Visual Studio 2019 or later, restore NuGet packages, and press F5.
3. If your SQL Server is not LocalDB, change the connection string in `AutoHubApp/App.config`.

Built with C#, .NET Framework 4.7.2, Windows Forms, Entity Framework 6 and SQL Server.

## Credits

Group project for CS 340 Databases at LUMS.
