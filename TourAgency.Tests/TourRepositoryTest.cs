using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;

namespace TourAgency.Tests;

public class TourRepositoryTest : Tests
{
    [Test]
    
    public void GetById_ExistingTour_ReturnsTour()
    {
        // Arrange
        var expected = DbContext.Tour.First();

        // Act
        var actual = UnitOfWork.TourRepository.GetById(expected.TourId);

        // Assert
        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.TourId, Is.EqualTo(expected.TourId));
        Assert.That(actual.TourName, Is.EqualTo(expected.TourName));
    }
    
    [Test]
    public void GetById_NonExistingTour_ThrowsKeyNotFoundException()
    {
        // Arrange
        var nonExistingId = -1;

        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.TourRepository.GetById(nonExistingId));
    }
    
    [Test]
    public void GetAll_TourExist_ReturnsAllTour()
    {
        // Arrange
        var expected = DbContext.Tour.ToList();

        // Act
        var actual = UnitOfWork.TourRepository.GetAll().ToList();

        // Assert
        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.Count, Is.EqualTo(expected.Count));
        Assert.That(actual.Select(t => t.TourId),
            Is.EquivalentTo(expected.Select(t => t.TourId)));
    }
    
    [Test]
    public void Add_AddsTour()
    {
        // Arrange
        var tour = new Tour
        {
            TourName = "New Tour"
        };

        // Act
        UnitOfWork.TourRepository.Insert(tour);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Tour
            .FirstOrDefault(t => t.TourName == "New Tour");

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.TourName, Is.EqualTo(tour.TourName));
    }
    
    [Test]
    public void Update_UpdatesTour()
    {
        // Arrange
        var expected = DbContext.Tour.First();

        expected.TourName = "Updated Tour";

        // Act
        UnitOfWork.TourRepository.Update(expected);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Tour
            .FirstOrDefault(t => t.TourId == expected.TourId);

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.TourId, Is.EqualTo(expected.TourId));
        Assert.That(actual.TourName, Is.EqualTo("Updated Tour"));
    }
    
    [Test]
    public void Delete_DeletesTour()
    {
        // Arrange
        var expected = DbContext.Tour.First();
        var tourId = expected.TourId;

        // Act
        UnitOfWork.TourRepository.Delete(tourId);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Tour.AsNoTracking()
            .First(t => t.TourId == tourId);

        Assert.That(actual.IsActive, Is.False);
    }
}