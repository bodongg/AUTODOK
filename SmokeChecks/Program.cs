using AUTODOK.Data;

DataStore.Seed();
var fleet = DataStore.CarList();
Check(fleet.Count == 8, "The classroom demo starts with eight cars.");
Check(DataStore.RentalList().Count(rental => rental.Status == "Active") == 1,
    "The seed data contains one active rental.");

DataStore.Seed();
Check(DataStore.CarList().Count == fleet.Count, "Seeding twice leaves the fleet unchanged.");

var car = fleet.First(vehicle => vehicle.Status == "Available");
var pickup = DateTime.Today.AddDays(1);
var rental = DataStore.BookCar(car.CarID, "Smoke Check", "09000000001", "DEMO-123",
    pickup, pickup.AddDays(2), "Davao City", "Davao City", true, "Cash");

Check(rental.NumberOfDays == 2, "The rental counts calendar days between pickup and return.");
Check(rental.TotalAmount == 2 * car.PricePerDay + 500m,
    "The total includes two daily charges and the insurance fee.");
Check(DataStore.FindCar(car.CarID)?.Status == "Rented",
    "A booked car is unavailable to other reservations.");

var payment = DataStore.PaymentList().Single(item => item.RentalID == rental.RentalID);
Check(payment.Status == "Pending" && payment.Amount == rental.TotalAmount,
    "Booking creates a pending payment for the rental total.");

Console.WriteLine("AUTODOK smoke checks passed.");

static void Check(bool condition, string message)
{
    if (!condition)
        throw new InvalidOperationException(message);
}
