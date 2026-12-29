namespace dotnetService.Domain;

public class DepartmentLocation
{
    private DepartmentLocation()
    {
        
    }
      public DepartmentLocation(Guid id, Department department, Location location)
    {
        Id = id;
        DepartmentId = department.Id;
        LocationId = location.Id;
    }
    public Guid Id { get; }
    public Guid DepartmentId { get; private set; }
    public Guid LocationId { get; private set; }

    //при необходимости:  IsPrimary
}
