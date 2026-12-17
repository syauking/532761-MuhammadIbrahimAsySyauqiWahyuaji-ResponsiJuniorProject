namespace PayrollApp.Models;

// INHERITANCE: Developer "is a" Person (Id and Name come from the base class).
public class Developer : Person
{
    public static readonly string[] ValidStatuses = { "Permanent", "Contract", "Freelance", "Probation" };

    // ENCAPSULATION: private fields, validated public properties.
    private string _contractStatus = "";
    private int _featuresCompleted;
    private int _bugCount;

    public string ContractStatus
    {
        get => _contractStatus;
        set
        {
            if (Array.IndexOf(ValidStatuses, value) < 0)
                throw new ArgumentException("Invalid contract status.");
            _contractStatus = value;
        }
    }

    public int FeaturesCompleted
    {
        get => _featuresCompleted;
        set
        {
            if (value < 0) throw new ArgumentException("Features completed cannot be negative.");
            _featuresCompleted = value;
        }
    }

    public int BugCount
    {
        get => _bugCount;
        set
        {
            if (value < 0) throw new ArgumentException("Bug count cannot be negative.");
            _bugCount = value;
        }
    }

    public Developer(int id, string name, string contractStatus, int featuresCompleted, int bugCount)
        : base(id, name)   // calls the Person constructor
    {
        ContractStatus = contractStatus;
        FeaturesCompleted = featuresCompleted;
        BugCount = bugCount;
    }

    // Overrides the abstract method of Person.
    public override string GetSummary() =>
        $"{Name} ({ContractStatus}): {FeaturesCompleted} features, {BugCount} bugs";
}
