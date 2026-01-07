using warehousApp.Domain.Models;
using warehousApp.Infrastructure.Repostories;

public class ProductService
{
    private readonly IRepostory<Product> _repo;

    public ProductService(IRepostory<Product> repo)
    {
        _repo = repo;
    }

    public List<Product> GetAll() => _repo.GetAll();
    // add product 
    public void Add(string name, decimal price, int quantity)
    {
        var products = _repo.GetAll();

        var newProduct = new Product
        {
            Id = products.Count == 0 ? 1 : products.Max(p => p.Id) + 1,
            Name = name,
            Price = price,
            Quantity = quantity
        };

        products.Add(newProduct);
        _repo.SaveAll(products);
    }
    // update product 
    public bool Update(int id, string name, decimal price, int quantity)
    {
        var products = _repo.GetAll();

        var product = products.FirstOrDefault(p => p.Id == id);

        if (product == null) return false;

        product.Name = name;
        product.Price = price;
        product.Quantity = quantity;

        _repo.SaveAll(products);
        return true;
    }
    // delete product
    public bool Delete(int id)
    {
        var products = _repo.GetAll();
        var product = products.FirstOrDefault(p => p.Id == id);

        if (product == null) return false;

        products.Remove(product);
        _repo.SaveAll(products);
        return true;
    }

    // Decrease Stock>
    public void DecreaseStock(int productId , int quantity )
    {
        var products = _repo.GetAll();
        var product = products.FirstOrDefault(p=> p.Id == productId);
        if (product == null) return;
        product.Quantity -= quantity;
        if(product.Quantity <= 0) product.Quantity = 0 ;
        _repo.SaveAll(products);
    }
}
