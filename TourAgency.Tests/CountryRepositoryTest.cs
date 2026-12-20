using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;

namespace TourAgency.Tests;

public class CountryRepositoryTest : Tests
{
    [Test]
    
    public void GetById_ExistingCountry_ReturnsCountry()
    {
        // Arrange
        var expected = DbContext.Country.First();

        // Act
        var actual = UnitOfWork.CountryRepository.GetById(expected.CountryId);

        // Assert
        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.CountryId, Is.EqualTo(expected.CountryId));
        Assert.That(actual.CountryName, Is.EqualTo(expected.CountryName));
    }
    
    [Test]
    public void GetById_NonExistingCountry_ThrowsKeyNotFoundException()
    {
        // Arrange
        var nonExistingId = -1;

        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.CountryRepository.GetById(nonExistingId));
    }
    
    [Test]
    public void GetAll_CountriesExist_ReturnsAllCountries()
    {
        // Arrange
        var expected = DbContext.Country.ToList();

        // Act
        var actual = UnitOfWork.CountryRepository.GetAll().ToList();

        // Assert
        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.Count, Is.EqualTo(expected.Count));
        Assert.That(actual.Select(c => c.CountryId),
            Is.EquivalentTo(expected.Select(c => c.CountryId)));
    }
    
    [Test]
    public void Add_AddsCountry()
    {
        // Arrange
        var country = new Country
        {
            CountryName = "Japan"
        };

        // Act
        UnitOfWork.CountryRepository.Insert(country);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Country
            .FirstOrDefault(c => c.CountryName == "Japan");

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.CountryName, Is.EqualTo(country.CountryName));
    }
    
    [Test]
    public void Update_UpdatesCountry()
    {
        // Arrange
        var expected = DbContext.Country.First();

        expected.CountryName = "Updated Country";

        // Act
        UnitOfWork.CountryRepository.Update(expected);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Country
            .FirstOrDefault(c => c.CountryId == expected.CountryId);

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.CountryId, Is.EqualTo(expected.CountryId));
        Assert.That(actual.CountryName, Is.EqualTo("Updated Country"));
    }
    
    [Test]
    public void Delete_DeletesCountry()
    {
        // Arrange
        var expected = DbContext.Country.First();
        var countryId = expected.CountryId;

        // Act
        UnitOfWork.CountryRepository.Delete(countryId);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Country.AsNoTracking()
            .First(c => c.CountryId == countryId);

        Assert.That(actual.IsActive, Is.False);
    }
}