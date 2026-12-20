using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;

namespace TourAgency.Tests;

public class TouristRepositoryTest : Tests
{
    [Test]
    
    public void GetById_ExistingTourist_ReturnsTourist()
    {
        // Arrange
        var expected = DbContext.Tourist.First();

        // Act
        var actual = UnitOfWork.TouristRepository.GetById(expected.TouristId);

        // Assert
        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.TouristId, Is.EqualTo(expected.TouristId));
        Assert.That(actual.TouristName, Is.EqualTo(expected.TouristName));
    }
    
    [Test]
    public void GetById_NonExistingTourist_ThrowsKeyNotFoundException()
    {
        // Arrange
        var nonExistingId = -1;

        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.TouristRepository.GetById(nonExistingId));
    }
    
    [Test]
    public void GetAll_TouristExist_ReturnsAllTourist()
    {
        // Arrange
        var expected = DbContext.Tourist.ToList();

        // Act
        var actual = UnitOfWork.TouristRepository.GetAll().ToList();

        // Assert
        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.Count, Is.EqualTo(expected.Count));
        Assert.That(actual.Select(t => t.TouristId),
            Is.EquivalentTo(expected.Select(t => t.TouristId)));
    }
    
    [Test]
    public void Add_AddsTourist()
    {
        // Arrange
        var tourist = new Tourist
        {
            TouristName = "New Tourist"
        };

        // Act
        UnitOfWork.TouristRepository.Insert(tourist);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Tourist
            .FirstOrDefault(t => t.TouristName == "New Tourist");

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.TouristName, Is.EqualTo(tourist.TouristName));
    }
    
    [Test]
    public void Update_UpdatesTourist()
    {
        // Arrange
        var expected = DbContext.Tourist.First();

        expected.TouristName = "Updated Tourist";

        // Act
        UnitOfWork.TouristRepository.Update(expected);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Tourist
            .FirstOrDefault(t => t.TouristId == expected.TouristId);

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.TouristId, Is.EqualTo(expected.TouristId));
        Assert.That(actual.TouristName, Is.EqualTo("Updated Tourist"));
    }
    
    [Test]
    public void Delete_DeletesTourist()
    {
        // Arrange
        var expected = DbContext.Tourist.First();
        var touristId = expected.TouristId;

        // Act
        UnitOfWork.TouristRepository.Delete(touristId);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Tourist.AsNoTracking()
            .First(t => t.TouristId == touristId);

        Assert.That(actual.IsActive, Is.False);
    }
}