namespace Practice4;

public class Article : LearningMaterial
{
    private string _topic; // тематика статті

    public Article(string code, string title, int duration, string topic)
        : base(code, title, duration)
    {
        this._topic = topic;
    }

    public string Topic => _topic;

    // перевизначення GetInfo
    public override string GetInfo()
    {
        return $"Стаття | {base.GetInfo()} | Тематика: {_topic}";
    }

    public override bool Equals(object? obj)
    {
        if (obj is not Article other) return false;
        return base.Equals(obj) && _topic == other._topic;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(base.GetHashCode(), _topic);
    }
}
