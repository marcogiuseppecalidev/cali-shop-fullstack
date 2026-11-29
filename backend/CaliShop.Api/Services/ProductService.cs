
using CaliShop.Api.Models;

namespace CaliShop.Api.Services;

public class ProductService
{
    // Lista temporanea dei prodotti
    private readonly List<Product> _products = new()
    {
        new Product(1, "Luffy Funko Pop", "Funko Pop", 12.90m, 15),
        new Product(2, "Fuggler Monster", "Fuggler", 19.90m, 8),
        new Product(3, "Goku Action Figure", "Action Figure", 24.90m, 5)
    };

    // Recupera tutti i prodotti
    public List<Product> GetAllProducts()
    {
        return _products;
    }

    // Recupera un prodotto tramite ID
    public Product? GetProductById(int id)
    {
        return _products.FirstOrDefault(product => product.Id == id);
    }

    // Aggiunge un nuovo prodotto alla lista
    public Product AddProduct(CreateProductRequest request)
    {
        // Genera automaticamente il prossimo ID
        int newId = _products.Max(product => product.Id) + 1;

        // Crea il nuovo prodotto
        var newProduct = new Product(
            newId,
            request.Name,
            request.Category,
            request.Price,
            request.Stock
        );

        // Aggiunge il prodotto alla lista
        _products.Add(newProduct);

        return newProduct;
    }

    // Modifica un prodotto esistente
    public Product? UpdateProduct(int id, UpdateProductRequest request)
    {
        // Cerchiamo il prodotto tramite ID
        var product = GetProductById(id);

        if (product == null)
        {
            return null;
        }

        // Creiamo il prodotto aggiornato
        var updatedProduct = new Product(
            id,
            request.Name,
            request.Category,
            request.Price,
            request.Stock
        );

        // Troviamo la posizione del prodotto nella lista
        int index = _products.FindIndex(product => product.Id == id);

        // Sostituiamo il vecchio prodotto
        _products[index] = updatedProduct;

        return updatedProduct;
    }

    // Elimina un prodotto tramite ID
    public bool DeleteProduct(int id)
    {
        // Cerchiamo il prodotto
        var product = GetProductById(id);

        if (product == null)
        {
            return false;
        }

        // Rimuoviamo il prodotto dalla lista
        _products.Remove(product);

        return true;
    }
}
