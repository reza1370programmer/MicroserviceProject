using Catalog.Domain.ValueObject;
using SharedKernel.Domain.ValueObject;

namespace Catalog.Domain.Entity;

public class Product
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public Money Price { get; private set; } = null;
    public ProductDescription Description { get; private set; }
    public SKU Sku { get; private set; }
    public Guid CategoryId { get; private set; }
    public Category Category { get; set; }
    public DateTime CreateAt { get; private set; }
    public DateTime? UpdateAt { get; private set; }

    private Product() { }

    private Product(string name, Money price, ProductDescription description, SKU sku, Guid categoryId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentNullException("Product name cannot be null or empty");

        Id = Guid.NewGuid();
        Name = name;
        Price = price;
        Description = description;
        Sku = sku;
        CategoryId = categoryId;
        CreateAt = DateTime.Now;
    }
    public static Product CreateProduct(string name, Money price, ProductDescription description, SKU sku, Guid categoryId)
    {
        return new Product(name, price, description, sku, categoryId);
    }

    public void PriceUpdate(Money price)
    {
        Price = price;
        UpdateAt = DateTime.Now;
    }

    public void UpdateDescription(ProductDescription description)
    {
        Description = description;
        UpdateAt = DateTime.Now;
    }
}