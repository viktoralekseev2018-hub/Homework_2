/// <summary>
/// Автомобильная марка (справочная таблица, сторона «один»)
/// </summary>
class Brand
{
    public int Id { get; set; }
    public string Name { get; set; }
    public Brand(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public Brand() : this(0, "") { }
    public override string ToString() => $"[{Id}] {Name}";
}