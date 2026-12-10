using CrudDemoApi.Models;

namespace CrudDemoApi.Services
{
    public class ProductServices
    {
        private readonly List<Product> _products = [
            new() {id=1,name="Laptop",price=330.34m}
            ];

        public List<Product> GetAll() => _products;

        public Product? GetById(int id) =>
            _products.FirstOrDefault(p => p.id == id);

        public Product Add(string name,decimal price)
        {
            var nextId = _products.Count == 0 ? 1 : _products.Max(p => p.id) + 1;
            var newProduct = new Product
            {
                id = nextId,
                name = name.Trim(),
                price = price
            };

            _products.Add(newProduct);
            return (newProduct);

        }

        public Product? Update(int id,string name,decimal price)
        {
            var exist = GetById(id);

            if(exist is null)
            {
                return null;
            }
            exist.name = name.Trim();
            exist.price = price;

            return exist;
        }

        public bool Delete(int id)
        {
            var exist = GetById(id);

            if(exist is null)
            {
                return false;
            }

            _products.Remove(exist);
            return true;
        }
    }
}
