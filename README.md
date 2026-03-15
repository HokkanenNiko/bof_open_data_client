# Bank of Finland Open Data Viewer

Web application for browsing Bank of Finland open data. Shows euro banknote issuance data and ECB reference exchange rates for a selected time period.

## Projects

- **BofApi** — ASP.NET API backend. Proxies requests to the Bank of Finland Open Data APIs (time series for banknotes, reference rates for exchange rates).
- **BofFront** — ASP.NET Core MVC frontend. Lets the user pick a date range and currency, then displays banknote issuance and exchange rate data in tables. Stateless request/response model — no persistent connections needed.

## Running with Docker

```
docker compose up --build
```

- Frontend: http://localhost:5200
- API: http://localhost:5100

## Running locally

Requires .NET 8 SDK.

```
cd src/BofApi
dotnet run

cd src/BofFront
dotnet run
```

When running locally, the frontend expects the API at `http://localhost:5100`. This is configured in `src/BofFront/appsettings.json`.

## External APIs used

- Time series (banknote issuance): `https://api.boffsaopendata.fi/v4/observations/BOF_BKN1_PUBL`
- Reference rates (exchange rates): `https://api.boffsaopendata.fi/referencerates/v2/api/V2`
