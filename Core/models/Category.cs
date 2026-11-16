namespace BlackCash.Core.models;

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

    public void UpdateCategory(string name, string description)
    {
        if(name == "" || name == null)
        {
            throw new ArgumentException("Invalid Category");
        }
        Name = name;
        Description = description;
    }
    public void UpdateCategory(string name)
    {
        if(name == "" || name == null)
        {
            throw new ArgumentException("Invalid Category");
        }
        Name = name;
    }
}