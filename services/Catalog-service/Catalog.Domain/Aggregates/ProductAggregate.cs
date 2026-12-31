using Catalog.Domain.DomainEvents;
using Catalog.Domain.Entity;
using Catalog.Domain.ValueObject;
using SharedKernel.Domain.ValueObject;

namespace Catalog.Domain.Aggregates;

public class ProductAggregate
{
    public Product Product { get; private set; } = null;
    private readonly List<object> _domainEvents = new();
    public IReadOnlyCollection<object> DomainEvents => _domainEvents;


    //ctor
    private ProductAggregate() { }

    private ProductAggregate(Product product)
    {
        Product = product;
        AddDoaminEvents(
            new ProductCreatedEvent()
            {
                ProductId = Product.Id,
                CategoryId = Product.CategoryId,
                CreateAt = Product.CreateAt,
                Name = Product.Name,
                Price = Product.Price.Amount,
                Sku = Product.Sku.Value
            });
    }

    public static ProductAggregate CreateProduct(string name, Money price, ProductDescription description, SKU sku,
        Guid categoryId)

    {
        var porduct = Product.CreateProduct(name, price, description, sku, categoryId);

        return new ProductAggregate(porduct);
    }

    public void UpdateProductPrice(Money price)
    {
        var oldprice = Product.Price;
        Product.PriceUpdate(price);
        AddDoaminEvents(new ProductPriceUpdatedEvent()
        {
            ProductId = Product.Id,
            NewPrice = price.Amount,
            oldPrice = oldprice.Amount,
            UpdateAt = DateTime.UtcNow
        });
    }
    //methods

    public void ClearDomainEvents() => _domainEvents.Clear();

    private void AddDoaminEvents(object eventItem)
    {
        _domainEvents.Add(eventItem);
    }
}