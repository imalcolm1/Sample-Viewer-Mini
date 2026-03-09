namespace SampleViewerMini;

[AttributeUsage(AttributeTargets.Class)]
public class SampleNameAttribute : Attribute
{
    private readonly string _name;

    public SampleNameAttribute(string name)
    {
        _name = name;
    }

    public string Name { get { return _name; } }
}