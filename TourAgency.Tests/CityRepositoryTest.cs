using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;

namespace TourAgency.Tests;

public class CityRepositoryTest : Tests
{
    [Test]
    
    public void GetById_ExistingCity_ReturnsCity()
    {
        // Arrange
        var expected = DbContext.City.First();

        // Act
        var actual = UnitOfWork.CityRepository.GetById(expected.CityId);

        // Assert
        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.CityId, Is.EqualTo(expected.CityId));
        Assert.That(actual.CityName, Is.EqualTo(expected.CityName));
    }
    
    [Test]
    public void GetById_NonExistingCity_ThrowsKeyNotFoundException()
    {
        // Arrange
        var nonExistingId = -1;

        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.CityRepository.GetById(nonExistingId));
    }
    
    [Test]
    public void GetAll_CityExist_ReturnsAllCities()
    {
        // Arrange
        var expected = DbContext.City.ToList();

        // Act
        var actual = UnitOfWork.CityRepository.GetAll().ToList();

        // Assert
        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.Count, Is.EqualTo(expected.Count));
        Assert.That(actual.Select(c => c.CityId),
            Is.EquivalentTo(expected.Select(c => c.CityId)));
    }
    
    [Test]
    public void Add_AddsCity()
    {
        // Arrange
        var city = new City
        {
            CityName = "Kutaisi",
            CountryId = 4
        };

        // Act
        UnitOfWork.CityRepository.Insert(city);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.City
            .FirstOrDefault(c => c.CityName == "Kutaisi");

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.CityName, Is.EqualTo(city.CityName));
    }
    
    [Test]
    public void Update_UpdatesCity()
    {
        // Arrange
        var expected = DbContext.City.First();

        expected.CityName = "Updated City";

        // Act
        UnitOfWork.CityRepository.Update(expected);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.City
            .FirstOrDefault(c => c.CityId == expected.CityId);

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.CityId, Is.EqualTo(expected.CityId));
        Assert.That(actual.CityName, Is.EqualTo("Updated City"));
    }
    
    [Test]
    public void Delete_DeletesCity()
    {
        // Arrange
        var expected = DbContext.City.First();
        var cityId = expected.CityId;

        // Act
        UnitOfWork.CityRepository.Delete(cityId);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.City.AsNoTracking()
            .First(c => c.CityId == cityId);

        Assert.That(actual.IsActive, Is.False);
    }
}