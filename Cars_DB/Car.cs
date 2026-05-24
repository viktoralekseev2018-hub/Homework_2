using System;

/// <summary>
/// Автомобиль (основная таблица, сторона «много»)
/// </summary>
class Car
{
    public int Id { get; set; }
    public int BrandId { get; set; }
    public string Name { get; set; }
    private int _horsepower;
    /// <summary>
    /// Мощность двигателя (не может быть отрицательной)
    /// </summary>
    public int Horsepower
    {
        get => _horsepower;
        set
        {
            if (value < 0)
                throw new ArgumentException("Мощность двигателя не может быть отрицательной");
            _horsepower = value;
        }
    }
    public Car(int id, int brandId, string name, int horsepower)
    {
        Id = id;
        BrandId = brandId;
        Name = name;
        Horsepower = horsepower;
    }
    public Car() : this(0, 0, "", 0) { }
    public override string ToString() => $"[{Id}] {Name}, марка #{BrandId}, мощность: {Horsepower} л.с.";
}