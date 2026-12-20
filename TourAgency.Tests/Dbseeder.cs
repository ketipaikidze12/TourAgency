
using TourAgency.Entities;
using TourAgency.Repositories;

namespace TourAgency.Tests;

public class Dbseeder
{
    private readonly TourAgencyDbContext _context;

    public Dbseeder(TourAgencyDbContext context)
    {
        _context = context;
    }

    public void SeedDatabase()
    {
        // Countries
        var countries = new List<Country>
        {
            new() { CountryName = "Georgia", IsActive = true },
            new() { CountryName = "Italy", IsActive = true },
            new() { CountryName = "France", IsActive = true },
            new() { CountryName = "Spain", IsActive = true },
            new() { CountryName = "Greece", IsActive = true }
        };

        _context.Set<Country>().AddRange(countries);
        _context.SaveChanges();

        // Cities
        var cities = new List<City>
        {
            new() { CityName = "Tbilisi", CountryId = countries[0].CountryId, IsActive = true },
            new() { CityName = "Batumi", CountryId = countries[0].CountryId, IsActive = true },
            new() { CityName = "Rome", CountryId = countries[1].CountryId, IsActive = true },
            new() { CityName = "Florence", CountryId = countries[1].CountryId, IsActive = true },
            new() { CityName = "Paris", CountryId = countries[2].CountryId, IsActive = true },
            new() { CityName = "Lyon", CountryId = countries[2].CountryId, IsActive = true },
            new() { CityName = "Madrid", CountryId = countries[3].CountryId, IsActive = true },
            new() { CityName = "Barcelona", CountryId = countries[3].CountryId, IsActive = true },
            new() { CityName = "Athens", CountryId = countries[4].CountryId, IsActive = true },
            new() { CityName = "Thessaloniki", CountryId = countries[4].CountryId, IsActive = true }
        };

        _context.Set<City>().AddRange(cities);
        _context.SaveChanges();

        // Extra Services
        var services = new List<ExtraService>
        {
            new() { ServiceName = "Wi-Fi", Description = "Free Wi-Fi", IsActive = true },
            new() { ServiceName = "Breakfast", Description = "Daily breakfast", IsActive = true },
            new() { ServiceName = "Pool", Description = "Swimming pool", IsActive = true },
            new() { ServiceName = "Parking", Description = "Free parking", IsActive = true },
            new() { ServiceName = "Spa", Description = "Spa service", IsActive = true }
        };

        _context.Set<ExtraService>().AddRange(services);
        _context.SaveChanges();

        // Hotels
        var hotels = new List<Hotel>
        {
            new() { HotelName = "Tbilisi Hotel", Rating = 4, PricePerDay = 120, IncludesFood = true, CityId = cities[0].CityId, IsActive = true },
            new() { HotelName = "Batumi Hotel", Rating = 5, PricePerDay = 180, IncludesFood = true, CityId = cities[1].CityId, IsActive = true },
            new() { HotelName = "Rome Hotel", Rating = 5, PricePerDay = 200, IncludesFood = true, CityId = cities[2].CityId, IsActive = true },
            new() { HotelName = "Florence Hotel", Rating = 4, PricePerDay = 150, IncludesFood = false, CityId = cities[3].CityId, IsActive = true },
            new() { HotelName = "Paris Hotel", Rating = 5, PricePerDay = 250, IncludesFood = true, CityId = cities[4].CityId, IsActive = true },
            new() { HotelName = "Lyon Hotel", Rating = 3, PricePerDay = 100, IncludesFood = false, CityId = cities[5].CityId, IsActive = true },
            new() { HotelName = "Madrid Hotel", Rating = 4, PricePerDay = 130, IncludesFood = true, CityId = cities[6].CityId, IsActive = true },
            new() { HotelName = "Barcelona Hotel", Rating = 5, PricePerDay = 190, IncludesFood = true, CityId = cities[7].CityId, IsActive = true },
            new() { HotelName = "Athens Hotel", Rating = 4, PricePerDay = 140, IncludesFood = false, CityId = cities[8].CityId, IsActive = true },
            new() { HotelName = "Thessaloniki Hotel", Rating = 3, PricePerDay = 110, IncludesFood = true, CityId = cities[9].CityId, IsActive = true },
            new() { HotelName = "Grand Tbilisi", Rating = 5, PricePerDay = 220, IncludesFood = true, CityId = cities[0].CityId, IsActive = true },
            new() { HotelName = "Sea View Batumi", Rating = 4, PricePerDay = 160, IncludesFood = false, CityId = cities[1].CityId, IsActive = true },
            new() { HotelName = "Grand Rome", Rating = 5, PricePerDay = 270, IncludesFood = true, CityId = cities[2].CityId, IsActive = true },
            new() { HotelName = "Paris Palace", Rating = 5, PricePerDay = 300, IncludesFood = true, CityId = cities[4].CityId, IsActive = true },
            new() { HotelName = "Madrid Plaza", Rating = 4, PricePerDay = 170, IncludesFood = true, CityId = cities[6].CityId, IsActive = true }
        };

        _context.Set<Hotel>().AddRange(hotels);
        _context.SaveChanges();

        // Hotel Extra Services
        var hotelServices = new List<HotelExtraService>
        {
            new() { HotelId = hotels[0].HotelId, ExtraServiceId = services[0].Id, Price = 0, IsAvailable = true },
            new() { HotelId = hotels[0].HotelId, ExtraServiceId = services[1].Id, Price = 20, IsAvailable = true },
            new() { HotelId = hotels[1].HotelId, ExtraServiceId = services[2].Id, Price = 30, IsAvailable = true },
            new() { HotelId = hotels[1].HotelId, ExtraServiceId = services[3].Id, Price = 0, IsAvailable = true },
            new() { HotelId = hotels[2].HotelId, ExtraServiceId = services[4].Id, Price = 50, IsAvailable = true },
            new() { HotelId = hotels[2].HotelId, ExtraServiceId = services[0].Id, Price = 0, IsAvailable = true }
        };

        _context.Set<HotelExtraService>().AddRange(hotelServices);
        _context.SaveChanges();

        // Tours
        var tours = new List<Tour>
        {
            new() { TourName = "Georgia Tour", TourCode = "T001", TotalPrice = 500, MaxParticipants = 20, StartDate = new DateTime(2027, 3, 1), EndDate = new DateTime(2027, 3, 5), IsActive = true },
            new() { TourName = "Italy Tour", TourCode = "T002", TotalPrice = 800, MaxParticipants = 15, StartDate = new DateTime(2027, 3, 10), EndDate = new DateTime(2027, 3, 15), IsActive = true },
            new() { TourName = "France Tour", TourCode = "T003", TotalPrice = 900, MaxParticipants = 20, StartDate = new DateTime(2027, 4, 1), EndDate = new DateTime(2027, 4, 5), IsActive = true },
            new() { TourName = "Spain Tour", TourCode = "T004", TotalPrice = 750, MaxParticipants = 15, StartDate = new DateTime(2027, 4, 10), EndDate = new DateTime(2027, 4, 15), IsActive = true },
            new() { TourName = "Greece Tour", TourCode = "T005", TotalPrice = 700, MaxParticipants = 20, StartDate = new DateTime(2027, 5, 1), EndDate = new DateTime(2027, 5, 5), IsActive = true },
            new() { TourName = "European Tour", TourCode = "T006", TotalPrice = 1200, MaxParticipants = 20, StartDate = new DateTime(2027, 5, 10), EndDate = new DateTime(2027, 5, 15), IsActive = true },
            new() { TourName = "Summer Tour", TourCode = "T007", TotalPrice = 1000, MaxParticipants = 15, StartDate = new DateTime(2027, 6, 1), EndDate = new DateTime(2027, 6, 5), IsActive = true },
            new() { TourName = "City Tour", TourCode = "T008", TotalPrice = 600, MaxParticipants = 20, StartDate = new DateTime(2027, 6, 10), EndDate = new DateTime(2027, 6, 15), IsActive = true },
            new() { TourName = "Holiday Tour", TourCode = "T009", TotalPrice = 850, MaxParticipants = 15, StartDate = new DateTime(2027, 7, 1), EndDate = new DateTime(2027, 7, 5), IsActive = true },
            new() { TourName = "World Tour", TourCode = "T010", TotalPrice = 1500, MaxParticipants = 20, StartDate = new DateTime(2027, 7, 10), EndDate = new DateTime(2027, 7, 15), IsActive = true }
        };

        _context.Set<Tour>().AddRange(tours);
        _context.SaveChanges();

        // Tour Cities
        var tourCities = new List<TourCity>
        {
            new() { TourId = tours[0].TourId, CityId = cities[0].CityId, Days = 2, StartDate = tours[0].StartDate, EndDate = tours[0].StartDate.AddDays(1), VisitOrder = 1 },
            new() { TourId = tours[0].TourId, CityId = cities[1].CityId, Days = 3, StartDate = tours[0].StartDate.AddDays(2), EndDate = tours[0].EndDate, VisitOrder = 2 },

            new() { TourId = tours[1].TourId, CityId = cities[2].CityId, Days = 2, StartDate = tours[1].StartDate, EndDate = tours[1].StartDate.AddDays(1), VisitOrder = 1 },
            new() { TourId = tours[1].TourId, CityId = cities[3].CityId, Days = 3, StartDate = tours[1].StartDate.AddDays(2), EndDate = tours[1].EndDate, VisitOrder = 2 },

            new() { TourId = tours[2].TourId, CityId = cities[4].CityId, Days = 2, StartDate = tours[2].StartDate, EndDate = tours[2].StartDate.AddDays(1), VisitOrder = 1 },
            new() { TourId = tours[2].TourId, CityId = cities[5].CityId, Days = 3, StartDate = tours[2].StartDate.AddDays(2), EndDate = tours[2].EndDate, VisitOrder = 2 },

            new() { TourId = tours[3].TourId, CityId = cities[6].CityId, Days = 2, StartDate = tours[3].StartDate, EndDate = tours[3].StartDate.AddDays(1), VisitOrder = 1 },
            new() { TourId = tours[3].TourId, CityId = cities[7].CityId, Days = 3, StartDate = tours[3].StartDate.AddDays(2), EndDate = tours[3].EndDate, VisitOrder = 2 },

            new() { TourId = tours[4].TourId, CityId = cities[8].CityId, Days = 2, StartDate = tours[4].StartDate, EndDate = tours[4].StartDate.AddDays(1), VisitOrder = 1 },
            new() { TourId = tours[4].TourId, CityId = cities[9].CityId, Days = 3, StartDate = tours[4].StartDate.AddDays(2), EndDate = tours[4].EndDate, VisitOrder = 2 },

            new() { TourId = tours[5].TourId, CityId = cities[0].CityId, Days = 2, StartDate = tours[5].StartDate, EndDate = tours[5].StartDate.AddDays(1), VisitOrder = 1 },
            new() { TourId = tours[5].TourId, CityId = cities[2].CityId, Days = 3, StartDate = tours[5].StartDate.AddDays(2), EndDate = tours[5].EndDate, VisitOrder = 2 },

            new() { TourId = tours[6].TourId, CityId = cities[4].CityId, Days = 2, StartDate = tours[6].StartDate, EndDate = tours[6].StartDate.AddDays(1), VisitOrder = 1 },
            new() { TourId = tours[6].TourId, CityId = cities[6].CityId, Days = 3, StartDate = tours[6].StartDate.AddDays(2), EndDate = tours[6].EndDate, VisitOrder = 2 },

            new() { TourId = tours[7].TourId, CityId = cities[1].CityId, Days = 2, StartDate = tours[7].StartDate, EndDate = tours[7].StartDate.AddDays(1), VisitOrder = 1 },
            new() { TourId = tours[7].TourId, CityId = cities[3].CityId, Days = 3, StartDate = tours[7].StartDate.AddDays(2), EndDate = tours[7].EndDate, VisitOrder = 2 },

            new() { TourId = tours[8].TourId, CityId = cities[5].CityId, Days = 2, StartDate = tours[8].StartDate, EndDate = tours[8].StartDate.AddDays(1), VisitOrder = 1 },
            new() { TourId = tours[8].TourId, CityId = cities[7].CityId, Days = 3, StartDate = tours[8].StartDate.AddDays(2), EndDate = tours[8].EndDate, VisitOrder = 2 },

            new() { TourId = tours[9].TourId, CityId = cities[8].CityId, Days = 2, StartDate = tours[9].StartDate, EndDate = tours[9].StartDate.AddDays(1), VisitOrder = 1 },
            new() { TourId = tours[9].TourId, CityId = cities[9].CityId, Days = 3, StartDate = tours[9].StartDate.AddDays(2), EndDate = tours[9].EndDate, VisitOrder = 2 }
        };

        _context.Set<TourCity>().AddRange(tourCities);
        _context.SaveChanges();

        // Tourists
        var tourists = new List<Tourist>
        {
            new() { TouristName = "Giorgi", TouristLastName = "Beridze", PersonalNumber = "01001001001", DateOfBirth = new DateTime(1995, 5, 10), PhoneNumber = "555111111", IsActive = true },
            new() { TouristName = "Nino", TouristLastName = "Gelashvili", PersonalNumber = "01001001002", DateOfBirth = new DateTime(1992, 3, 15), PhoneNumber = "555222222", IsActive = true },
            new() { TouristName = "Ana", TouristLastName = "Kapanadze", PersonalNumber = "01001001003", DateOfBirth = new DateTime(1998, 7, 20), PhoneNumber = "555333333", IsActive = true },
            new() { TouristName = "David", TouristLastName = "Maisuradze", PersonalNumber = "01001001004", DateOfBirth = new DateTime(1990, 1, 12), PhoneNumber = "555444444", IsActive = true },
            new() { TouristName = "Mariam", TouristLastName = "Lomidze", PersonalNumber = "01001001005", DateOfBirth = new DateTime(1996, 9, 5), PhoneNumber = "555555555", IsActive = true },
            new() { TouristName = "Luka", TouristLastName = "Japaridze", PersonalNumber = "01001001006", DateOfBirth = new DateTime(1994, 4, 18), PhoneNumber = "555666666", IsActive = true },
            new() { TouristName = "Saba", TouristLastName = "Tsiklauri", PersonalNumber = "01001001007", DateOfBirth = new DateTime(1993, 8, 22), PhoneNumber = "555777777", IsActive = true },
            new() { TouristName = "Elene", TouristLastName = "Chikovani", PersonalNumber = "01001001008", DateOfBirth = new DateTime(1997, 2, 14), PhoneNumber = "555888888", IsActive = true },
            new() { TouristName = "Nika", TouristLastName = "Gogoladze", PersonalNumber = "01001001009", DateOfBirth = new DateTime(1991, 6, 30), PhoneNumber = "555999999", IsActive = true },
            new() { TouristName = "Tamar", TouristLastName = "Abashidze", PersonalNumber = "01001001010", DateOfBirth = new DateTime(1999, 11, 25), PhoneNumber = "555000000", IsActive = true }
        };

        _context.Set<Tourist>().AddRange(tourists);
        _context.SaveChanges();

        // Tourist Tours
        var touristTours = new List<TouristTour>
        {
            new() { TouristId = tourists[0].TouristId, TourId = tours[0].TourId, DepartureDate = tours[0].StartDate, ArrivalDate = tours[0].EndDate },
            new() { TouristId = tourists[1].TouristId, TourId = tours[1].TourId, DepartureDate = tours[1].StartDate, ArrivalDate = tours[1].EndDate },
            new() { TouristId = tourists[2].TouristId, TourId = tours[2].TourId, DepartureDate = tours[2].StartDate, ArrivalDate = tours[2].EndDate },
            new() { TouristId = tourists[3].TouristId, TourId = tours[3].TourId, DepartureDate = tours[3].StartDate, ArrivalDate = tours[3].EndDate },
            new() { TouristId = tourists[4].TouristId, TourId = tours[4].TourId, DepartureDate = tours[4].StartDate, ArrivalDate = tours[4].EndDate },
            new() { TouristId = tourists[5].TouristId, TourId = tours[5].TourId, DepartureDate = tours[5].StartDate, ArrivalDate = tours[5].EndDate },
            new() { TouristId = tourists[6].TouristId, TourId = tours[6].TourId, DepartureDate = tours[6].StartDate, ArrivalDate = tours[6].EndDate },
            new() { TouristId = tourists[7].TouristId, TourId = tours[7].TourId, DepartureDate = tours[7].StartDate, ArrivalDate = tours[7].EndDate },
            new() { TouristId = tourists[8].TouristId, TourId = tours[8].TourId, DepartureDate = tours[8].StartDate, ArrivalDate = tours[8].EndDate },
            new() { TouristId = tourists[9].TouristId, TourId = tours[9].TourId, DepartureDate = tours[9].StartDate, ArrivalDate = tours[9].EndDate }
        };

        _context.Set<TouristTour>().AddRange(touristTours);
        _context.SaveChanges();
    }

    public void ClearDatabase()
    {
        _context.Set<TouristTour>().RemoveRange(_context.Set<TouristTour>().ToList());
        _context.Set<TourCity>().RemoveRange(_context.Set<TourCity>().ToList());
        _context.Set<HotelExtraService>().RemoveRange(_context.Set<HotelExtraService>().ToList());

        _context.Set<Tour>().RemoveRange(_context.Set<Tour>().ToList());
        _context.Set<Tourist>().RemoveRange(_context.Set<Tourist>().ToList());
        _context.Set<Hotel>().RemoveRange(_context.Set<Hotel>().ToList());
        _context.Set<ExtraService>().RemoveRange(_context.Set<ExtraService>().ToList());
        _context.Set<City>().RemoveRange(_context.Set<City>().ToList());
        _context.Set<Country>().RemoveRange(_context.Set<Country>().ToList());

        _context.SaveChanges();
    }
}
