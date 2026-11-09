namespace BlackCash.models;

public class Category
{
    public int Id {get; private set;}
    public string Name {get; private set;}
    public string Description {get; private set;}
    public bool Active {get; private set;} = true;

    public Category(int id, string name, string description)
    {
        this.Id = id;
        this.Name = name;
        this.Description = description;
    }

    public void ShowDetails()
    {
        Console.WriteLine($"\nID: {Id}");
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Description: {Description}");
    }

    public void SwitchActive()
    {
        Active = !Active;
    }
}