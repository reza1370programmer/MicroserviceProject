namespace Catalog.Domain.Entity;

public class Category
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public DateTime CreateAt { get; private set; }
    public DateTime? UpateAt  { get;  private set; }
    
    private Category(){}

    private Category(Guid id, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        { throw new ArgumentException($"{nameof(name)} cannot be null or empty.");
        }
        Id = id;
        Name = name;
        CreateAt = DateTime.Now;
    }

    public static Category Create(Guid id, string name)
    {
        return new Category(id, name);
    }

    public void Update(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException($"{nameof(name)} cannot be null or empty.");
        }
            name = name.Trim();
            UpateAt = DateTime.Now;
    }
}