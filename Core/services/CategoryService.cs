using BlackCash.Core.models;

namespace BlackCash.Core.services;

public class CategoryService
{
    private int nextId = 1;
    private readonly List<Category> categories = new List<Category>();
    private readonly TransactionService ts;

    public CategoryService(TransactionService ts)
    {
        this.ts = ts;
    }

    public void AddCategory(string name, string description)
    {
        Category c = new Category(nextId, name, description);
        categories.Add(c);
        nextId++;
    }

    public IReadOnlyList<Category> GetAllCategories()
    {
        return categories.AsReadOnly();
    }

    public bool RemoveCategory(int id)
    {
        Category? category = categories.Find(c => c.Id == id);

        if(category == null || ts.HasTransactionsByCategory(id))
        {
            return false;
        }

        return categories.Remove(category);
    }

    public Category? GetCategoryById(int id)
    {
        return categories.Find(c => c.Id == id);
    }

    public bool DeactivateCategory(int id)
    {
        Category? category = categories.Find(c => c.Id == id);

        if(category == null)
        {
            return false;
        }

        if(category.Active == false)
        {
            return false;
        }

        category.SwitchActive();
        return true;
    }

    public bool ActivateCategory(int id)
    {
        Category? category = categories.Find(c => c.Id == id);

        if(category == null)
        {
            return false;
        }

        if(category.Active == true)
        {
            return false;
        }

        category.SwitchActive();
        return true;
    }

    public bool IsCategoryActive(int categoryId)
    {
        var cat = categories.Find(c => c.Id == categoryId);

        if(cat == null)
        {
            return false;
        }

        return cat.Active;
    }
}