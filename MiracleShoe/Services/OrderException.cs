namespace MiracleShoe.Services;

public class OrderException : Exception
{
    public OrderException(string message) : base(message)
    {
    }
}