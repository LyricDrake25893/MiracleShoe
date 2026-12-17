namespace MiracleShoe.ListItems;

public class UserOption
{
    public UserOption(int userId, string fullName)
    {
        UserId = userId;
        FullName = fullName;
    }

    public int UserId { get; }

    public string FullName { get; }
}