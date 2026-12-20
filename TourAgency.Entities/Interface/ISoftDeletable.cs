namespace TourAgency.Entities.Interface;

public interface ISoftDeletable : IUpdatable
{
    bool IsActive { get; set; }
}
