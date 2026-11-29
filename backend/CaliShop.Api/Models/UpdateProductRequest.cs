namespace CaliShop.Api.Models;

// Rappresenta i dati necessari per aggiornare un prodotto
public record UpdateProductRequest(
    string Name,
    string Category,
    decimal Price,
    int Stock
);