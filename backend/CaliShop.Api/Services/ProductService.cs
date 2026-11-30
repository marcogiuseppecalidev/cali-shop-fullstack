
using CaliShop.Api.Models;
using MySqlConnector;

namespace CaliShop.Api.Services;

public class ProductService
{
    // Stringa di connessione al database
    private readonly string _connectionString;

    // Costruttore del Service
    public ProductService(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Stringa di connessione non trovata.");
    }

    // Recupera tutti i prodotti
    public List<Product> GetAllProducts()
    {
        var products = new List<Product>();

        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        string sql = "SELECT id, name, category, price, stock FROM products";

        using var command = new MySqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            products.Add(new Product(
                reader.GetInt32("id"),
                reader.GetString("name"),
                reader.GetString("category"),
                reader.GetDecimal("price"),
                reader.GetInt32("stock")
            ));
        }

        return products;
    }

    // Recupera un prodotto tramite ID
    public Product? GetProductById(int id)
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        string sql = "SELECT id, name, category, price, stock FROM products WHERE id = @id";

        using var command = new MySqlCommand(sql, connection);

        command.Parameters.AddWithValue("@id", id);

        using var reader = command.ExecuteReader();

        if (reader.Read())
        {
            return new Product(
                reader.GetInt32("id"),
                reader.GetString("name"),
                reader.GetString("category"),
                reader.GetDecimal("price"),
                reader.GetInt32("stock")
            );
        }

        return null;
    }

    // Aggiunge un nuovo prodotto
    public Product AddProduct(CreateProductRequest request)
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        string sql = @"INSERT INTO products
                       (name, category, price, stock)
                       VALUES
                       (@name, @category, @price, @stock)";

        using var command = new MySqlCommand(sql, connection);

        command.Parameters.AddWithValue("@name", request.Name);
        command.Parameters.AddWithValue("@category", request.Category);
        command.Parameters.AddWithValue("@price", request.Price);
        command.Parameters.AddWithValue("@stock", request.Stock);

        command.ExecuteNonQuery();

        int newId = (int)command.LastInsertedId;

        return new Product(
            newId,
            request.Name,
            request.Category,
            request.Price,
            request.Stock
        );
    }

    // Modifica un prodotto esistente
    public Product? UpdateProduct(int id, UpdateProductRequest request)
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        string sql = @"UPDATE products
                       SET name = @name,
                           category = @category,
                           price = @price,
                           stock = @stock
                       WHERE id = @id";

        using var command = new MySqlCommand(sql, connection);

        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@name", request.Name);
        command.Parameters.AddWithValue("@category", request.Category);
        command.Parameters.AddWithValue("@price", request.Price);
        command.Parameters.AddWithValue("@stock", request.Stock);

        int affectedRows = command.ExecuteNonQuery();

        if (affectedRows == 0)
        {
            return null;
        }

        return new Product(
            id,
            request.Name,
            request.Category,
            request.Price,
            request.Stock
        );
    }

    // Elimina un prodotto tramite ID
    public bool DeleteProduct(int id)
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        string sql = "DELETE FROM products WHERE id = @id";

        using var command = new MySqlCommand(sql, connection);

        command.Parameters.AddWithValue("@id", id);

        int affectedRows = command.ExecuteNonQuery();

        return affectedRows > 0;
    }
}
