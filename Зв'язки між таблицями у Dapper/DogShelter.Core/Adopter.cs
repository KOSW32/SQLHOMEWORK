namespace DogShelter.Core;

/// <summary>Опікун. Один опікун може забрати декілька собак (зв'язок 1 : N).</summary>
public class Adopter
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";

    /// <summary>Навігаційна властивість: собаки цього опікуна.</summary>
    public List<Dog> Dogs { get; set; } = new();

    public int DogsCount => Dogs.Count;

    public override string ToString() => $"{Name} ({Phone})";
}
