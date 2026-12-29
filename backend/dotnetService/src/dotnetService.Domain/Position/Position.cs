
namespace dotnetService.Domain;

public class Position
{
    private Position()
    {
        
    }
    public Position(Guid id, Guid departmentId)
    {
        Id = id;
        DepartmentId = departmentId;
        CreateAt = DateTime.UtcNow;
        UpdateAt = CreateAt;
    }
    public Guid Id { get; private set; }
    public Guid DepartmentId { get; }
    private readonly List<DepartmentPosition> _positions = [];
    public IReadOnlyList<DepartmentPosition> Positions => _positions;
    public string? Name { get; private set; }
    public DateTime CreateAt { get; set; }
    public DateTime UpdateAt { get; set; }
}
