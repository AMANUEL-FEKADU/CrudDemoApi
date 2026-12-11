using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CrudDemoApi.Models;
using CrudDemoApi.Services;

namespace CrudDemoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ProductServices _productservice;
        private readonly ExternalProductClient _externalClient;

        public ProductsController(ProductServices productservice, ExternalProductClient externalclient)
        {
            _productservice = productservice;
            _externalClient = externalclient;
        }


        [HttpGet]

        public ActionResult<List<Product>> GetAll()
        {
            return Ok(_productservice.GetAll());
        }

        [HttpGet("{id}")]

        public ActionResult<Product> GetById(int id)
        {
            var item = _productservice.GetById(id);

            if(item is null)
            {
                return NotFound();
            }
            return Ok(item);
        }

        [HttpPost]
        public ActionResult<Product> Create(CreateProductRequest request)
        {
            if(string.IsNullOrWhiteSpace(request.Name) || request.Price <= 0)
            {
                return BadRequest("Name must not be empty and Price must be above 0");
            }

            var created = _productservice.Add(request.Name, request.Price);



            return CreatedAtAction(nameof(GetById), new { id=created.id }, created);
        }

        [HttpPut("{id}")]

        public ActionResult<Product> Update(int id,CreateProductRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Name) || request.Price <= 0)
            {
                return BadRequest("Name is required and price must be greater than zero.");
            }

            var updated = _productservice.Update(id, request.Name, request.Price);
            if (updated is null)
            {
                return NotFound();
            }

            return Ok(updated);
        }

        [HttpDelete("{id}")]

        public IActionResult Delete(int id)
        {
            var deleted = _productservice.Delete(id);
            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpGet("external/{id}")]
        public async Task<ActionResult<Product>> GetFromExternal(int id)
        {
            var product = await _externalClient.GetExternalPostAsync(id);

            if (product is null)
            {
                return NotFound();
            }

            var products = new Product
            {
                id = product.Id,
                name = product.Title,
                price = 10
            };

            return Ok(products);
        }
    }
}
