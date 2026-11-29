
using CaliShop.Api.Models;
using CaliShop.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CaliShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ProductService _productService;

    public ProductsController(ProductService productService)
    {
        _productService = productService;
    }

    // GET: api/products
    [HttpGet]
    public ActionResult<List<Product>> GetProducts()
    {
        var products = _productService.GetAllProducts();
        return Ok(products);
    }

    // GET: api/products/1
    [HttpGet("{id:int}")]
    public ActionResult<Product> GetProductById(int id)
    {
        var product = _productService.GetProductById(id);

        if (product == null)
        {
            return NotFound();
        }

        return Ok(product);
    }

    // POST: api/products
    [HttpPost]
    public ActionResult<Product> CreateProduct(CreateProductRequest request)
    {
        var newProduct = _productService.AddProduct(request);

        return CreatedAtAction(
            nameof(GetProductById),
            new { id = newProduct.Id },
            newProduct
        );
    }

    // PUT: api/products/1
    [HttpPut("{id:int}")]
    public ActionResult<Product> UpdateProduct(
        int id,
        UpdateProductRequest request)
    {
        var updatedProduct = _productService.UpdateProduct(id, request);

        if (updatedProduct == null)
        {
            return NotFound();
        }

        return Ok(updatedProduct);
    }

    // DELETE: api/products/1
    [HttpDelete("{id:int}")]
    public IActionResult DeleteProduct(int id)
    {
        bool deleted = _productService.DeleteProduct(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
