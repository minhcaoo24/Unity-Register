using SQLite;

public class User
{
    [PrimaryKey]
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public int PhoneNumber { get; set; }
}
