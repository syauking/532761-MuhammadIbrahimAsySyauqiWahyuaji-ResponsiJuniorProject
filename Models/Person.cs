namespace PayrollApp.Models;

// INHERITANCE: abstract base class. Developer inherits from it.
public abstract class Person
{
    // ENCAPSULATION: the field is private, only reachable through the property below.
    private string _name = "";

    public int Id { get; protected set; }

    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Name cannot be empty.");
            _name = value.Trim();
        }
    }

    protected Person(int id, string name)
    {
        Id = id;
        Name = name;   // goes through the validation in the setter
    }

    // Every subclass must provide its own summary (polymorphism).
    public abstract string GetSummary();
}
