using AUTODOK.Data;

DataStore.Seed();
var fleet = DataStore.CarList();
Check(fleet.Count == 8, "The classroom demo starts with eight cars.");
Check(DataStore.RentalList().Count(rental => rental.Status == "Active") == 1,
    "The seed data contains one active rental.");

DataStore.Seed();
Check(DataStore.CarList().Count == fleet.Count, "Seeding twice leaves the fleet unchanged.");

Console.WriteLine("AUTODOK smoke checks passed.");

static void Check(bool condition, string message)
{
    if (!condition)
        throw new InvalidOperationException(message);
}
