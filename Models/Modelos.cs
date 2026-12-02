namespace PruebaBackend.Models;

public record MensajeEntrada(string? From, string? MessageId, string? Name, string? Type, string? Text);
public record UsuarioExterno(int Id, string FirstName, string LastName, string BirthDate);
public record CarritosExterno(List<CarritoExterno> Carts);
public record CarritoExterno(List<ProductoExterno> Products);
public record ProductoExterno(string Title, decimal Price, int Quantity);