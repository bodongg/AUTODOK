# AUTODOK smoke checks

With the .NET 10 SDK installed, run these commands from the repository root:

```sh
dotnet build Cars/AUTODOK.csproj
dotnet run --project SmokeChecks/SmokeChecks.csproj
```

The checker starts with a fresh in-memory store. It verifies the demo fleet, booking totals, pending payments, vehicle availability, returns, and cancellations. A failed check exits with a message identifying the failed expectation.

The checker exercises the data store directly. To verify the Razor Pages interaction, start the app as described in the [project README](../README.md#open-in-your-ide), then walk through the catalog, booking, and admin steps there.
