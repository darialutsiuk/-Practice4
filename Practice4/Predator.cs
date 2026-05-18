namespace Practice4;

// клас Кігті
public class Claws
{
    private string _material;
    private int _length;

    public Claws(string material, int length)
    {
        this._material = material;
        this._length = length;
    }

    public string Material => _material;
    public int Length => _length;

    public override string ToString()
    {
        return $"Кігті: матеріал={_material}, довжина={_length}мм";
    }

    public override bool Equals(object? obj)
    {
        if (obj is not Claws other) return false;
        return _material == other._material && _length == other._length;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(_material, _length);
    }
}

// клас Зуби
public class Teeth
{
    private int _count;
    private string _type;

    public Teeth(int count, string type)
    {
        this._count = count;
        this._type = type;
    }

    public int Count => _count;
    public string Type => _type;

    public override string ToString()
    {
        return $"Зуби: кількість={_count}, тип={_type}";
    }

    public override bool Equals(object? obj)
    {
        if (obj is not Teeth other) return false;
        return _count == other._count && _type == other._type;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(_count, _type);
    }
}

// клас Хижак
public class Predator
{
    private string _name;
    private Claws _claws;
    private Teeth _teeth;

    public Predator(string name, Claws claws, Teeth teeth)
    {
        this._name = name;
        this._claws = claws;
        this._teeth = teeth;
    }

    public string Name => _name;

    public void Growl()
    {
        Console.WriteLine($"{_name} гарчить: Гррр!");
    }

    public void Run()
    {
        Console.WriteLine($"{_name} біжить на повній швидкості");
    }

    public void Sleep()
    {
        Console.WriteLine($"{_name} спить");
    }

    public void FindFood()
    {
        Console.WriteLine($"{_name} полює на здобич використовуючи {_claws} та {_teeth}");
    }

    public override string ToString()
    {
        return $"Хижак: {_name}\n  {_claws}\n  {_teeth}";
    }

    public override bool Equals(object? obj)
    {
        if (obj is not Predator other) return false;
        return _name == other._name;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(_name);
    }
}
