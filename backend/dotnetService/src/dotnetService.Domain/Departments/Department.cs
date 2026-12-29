using System.Diagnostics.Contracts;
using System.Dynamic;

namespace dotnetService.Domain;

public class Department

{
    //EF Core
    private Department()
    {
        
    }
    public Department(Guid id, string name, string slug, string path, Guid parentId, IEnumerable<DepartmentLocation> locations)
    {
        Id = id;
        Name = name;
        Slug = slug;
        Path = path;
        ParentId = parentId;
        CreateAt = DateTime.UtcNow;
        UpdateAt = CreateAt;
        _locations = locations.ToList();
    }

    public Guid Id { get; }

    private readonly List<DepartmentLocation> _locations = [];
    private readonly List<DepartmentPosition> _positions = [];
    public IReadOnlyList<DepartmentPosition> Positions => _positions;
    public string? Name { get; private set; }

    public string? Slug { get; private set; }

    public string? Path { get; private set; }

    public Guid ParentId { get; set; }

    public DateTime CreateAt { get; set; }

    public DateTime UpdateAt { get; set; }

    public int LocationCount => _locations.Count;

    public IReadOnlyCollection<DepartmentLocation> Locations => _locations;
}
