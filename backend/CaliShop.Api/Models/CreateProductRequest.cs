
namespace CaliShop.Api.Models;

// Rappresenta i dati necessari per creare un prodotto
public record CreateProductRequest(
    string Name,
    string Category,
    decimal Price,
    int Stock
);
