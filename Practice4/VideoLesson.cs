namespace Practice4;

public class VideoLesson : LearningMaterial
{
    private string _level; // basic або advanced

    public VideoLesson(string code, string title, int duration, string level)
        : base(code, title, duration)
    {
        this._level = level;
    }

    public string Level => _level;

    // перевизначення GetInfo
    public override string GetInfo()
    {
        return $"Відео | {base.GetInfo()} | Рівень: {_level}";
    }

    public override bool Equals(object? obj)
    {
        if (obj is not VideoLesson other) return false;
        return base.Equals(obj) && _level == other._level;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(base.GetHashCode(), _level);
    }
}
