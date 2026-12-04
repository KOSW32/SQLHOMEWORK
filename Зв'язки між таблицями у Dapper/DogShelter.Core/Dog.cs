namespace DogShelter.Core;

public class Dog
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Age { get; set; }
    public string Breed { get; set; } = "";
    public bool IsAdopted { get; set; }

    /// <summary>Зовнішній ключ: собаку може забрати лише один опікун (null — ще в притулку).</summary>
    public int? AdopterId { get; set; }

    /// <summary>Навігаційна властивість: опікун цієї собаки.</summary>
    public Adopter? Adopter { get; set; }

    public string StatusText => IsAdopted ? "Забрано" : "В притулку";
    public string AdopterName => Adopter?.Name ?? "";

    public override string ToString() => $"[{Id}] {Name} ({Breed}, {Age} р.)";
}
