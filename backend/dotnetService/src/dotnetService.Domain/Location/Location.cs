namespace dotnetService.Domain
{
    public class Location
    {
        //EF Core
        private Location()
        {
            
        }
        public Location(Guid id, string name, string address)
        {
            Id = id;
            Name = name;
            Address = address;
            CreateAt = DateTime.UtcNow;
            UpdateAt = CreateAt;
        }
        public Guid Id { get; }
        private readonly  List<DepartmentLocation> _locations = [];
        public string? Name { get; private set; }
        public string? Address { get; set; }
        public DateTime CreateAt { get; }
        public DateTime UpdateAt { get; set; }
        public IReadOnlyList<DepartmentLocation> Locations => _locations;
    }
}
