namespace Practice4;

// базовий абстрактний клас
public abstract class LearningMaterial
{
    private readonly string _code;
    private string _title;
    private int _duration; // хвилини
    private static int _totalCount = 0;

    public LearningMaterial(string code, string title, int duration)
    {
        this._code = code;
        this._title = title;
        this._duration = duration;
        _totalCount++;
    }

    public string Code => _code;
    public string Title => _title;
    public int Duration => _duration;

    // віртуальний метод - можна перевизначити в дочірніх класах
    public virtual string GetInfo()
    {
        return $"[{_code}] {_title} ({_duration} хв)";
    }

    // чи матеріал довгий (більше 30 хв)
    public bool IsLong()
    {
        return _duration > 30;
    }

    public static int GetTotalCount()
    {
        return _totalCount;
    }

    public override string ToString()
    {
        return GetInfo();
    }

    public override bool Equals(object? obj)
    {
        if (obj is not LearningMaterial other) return false;
        return _code == other._code;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(_code);
    }
}
