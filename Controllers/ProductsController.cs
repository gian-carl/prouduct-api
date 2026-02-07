using Microsoft.AspNetCore.Mvc;
using ProductsAPI.Models;

namespace ProductsAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private static List<Product> _products = new List<Product>
    {
        new Product { Id = 1, Name = "Laptop Dell XPS 13", Description = "13-inch laptop", Price = 1299.99m, Stock = 25, Category = "Electronics" },
        new Product { Id = 2, Name = "Wireless Mouse", Description = "Bluetooth mouse", Price = 39.99m, Stock = 100, Category = "Electronics" },
        new Product { Id = 3, Name = "Mechanical Keyboard", Description = "RGB keyboard", Price = 89.99m, Stock = 50, Category = "Electronics" },
        new Product { Id = 4, Name = "Coffee Mug", Description = "Ceramic mug", Price = 12.99m, Stock = 200, Category = "Home & Kitchen" },
        new Product { Id = 5, Name = "Desk Lamp", Description = "LED lamp", Price = 34.99m, Stock = 75, Category = "Home & Kitchen" }
    };
    
    private static int _nextId = 6;

    // GET: api/products
    [HttpGet]
    public IActionResult GetProducts()
    {
        return Ok(new { 
            Success = true,
            Message = "Products retrieved successfully",
            Data = _products 
        });
    }

    // GET: api/products/5
    [HttpGet("{id}")]
    public IActionResult GetProduct(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product == null)
            return NotFound(new { Success = false, Message = $"Product with ID {id} not found" });
        
        return Ok(new { 
            Success = true,
            Message = "Product retrieved successfully",
            Data = product 
        });
    }

    // POST: api/products
    [HttpPost]
    public IActionResult CreateProduct(Product product)
    {
        if (!ModelState.IsValid)
            return BadRequest(new { Success = false, Message = "Invalid product data" });

        // Check if product with same name exists
        if (_products.Any(p => p.Name.Equals(product.Name, StringComparison.OrdinalIgnoreCase)))
            return Conflict(new { Success = false, Message = "Product with same name already exists" });

        // Set new ID
        product.Id = _nextId++;
        product.CreatedDate = DateTime.UtcNow;
        
        // Add to list
        _products.Add(product);
        
        return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, new {
            Success = true,
            Message = "Product created successfully",
            Data = product
        });
    }

    // PUT: api/products/5
    [HttpPut("{id}")]
    public IActionResult UpdateProduct(int id, Product updatedProduct)
    {
        var existingProduct = _products.FirstOrDefault(p => p.Id == id);
        if (existingProduct == null)
            return NotFound(new { Success = false, Message = $"Product with ID {id} not found" });

        // Check if another product has the same name
        if (_products.Any(p => p.Id != id && p.Name.Equals(updatedProduct.Name, StringComparison.OrdinalIgnoreCase)))
            return Conflict(new { Success = false, Message = "Another product with same name already exists" });

        // Update properties
        existingProduct.Name = updatedProduct.Name;
        existingProduct.Description = updatedProduct.Description;
        existingProduct.Price = updatedProduct.Price;
        existingProduct.Stock = updatedProduct.Stock;
        existingProduct.Category = updatedProduct.Category;
        
        return Ok(new {
            Success = true,
            Message = "Product updated successfully",
            Data = existingProduct
        });
    }

    // DELETE: api/products/5
    [HttpDelete("{id}")]
    public IActionResult DeleteProduct(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product == null)
            return NotFound(new { Success = false, Message = $"Product with ID {id} not found" });

        _products.Remove(product);
        
        return Ok(new {
            Success = true,
            Message = "Product deleted successfully"
        });
    }

    // GET: api/products/categories
    [HttpGet("categories")]
    public IActionResult GetCategories()
    {
        var categories = _products
            .Where(p => !string.IsNullOrEmpty(p.Category))
            .Select(p => p.Category!)
            .Distinct()
            .OrderBy(c => c)
            .ToList();
            
        return Ok(new {
            Success = true,
            Message = "Categories retrieved successfully",
            Data = categories
        });
    }

    // GET: api/products/search?name=laptop
    [HttpGet("search")]
    public IActionResult SearchProducts([FromQuery] string name = "")
    {
        if (string.IsNullOrWhiteSpace(name))
            return BadRequest(new { Success = false, Message = "Search term is required" });

        var results = _products
            .Where(p => p.Name.Contains(name, StringComparison.OrdinalIgnoreCase) ||
                       (p.Description != null && p.Description.Contains(name, StringComparison.OrdinalIgnoreCase)))
            .ToList();
            
        return Ok(new {
            Success = true,
            Message = $"Found {results.Count} products",
            Data = results
        });
    }
}
