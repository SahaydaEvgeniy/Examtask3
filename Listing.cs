namespace Examtask3;

public sealed record Listing(int Id, string Address, int Price, int Area,
    string Description, string PhotoUrl)
{
    public static IReadOnlyList<Listing> All { get; } =
    [
        new(1, "Київ, вул. Антоновича, 24", 18000, 42,
            "Однокімнатна квартира з меблями та окремою кухнею.",
            "https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?w=900"),
        new(2, "Київ, вул. Межигірська, 15", 24000, 58,
            "Двокімнатна квартира на Подолі з балконом.",
            "https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?w=900")
    ];

    public static Listing? Find(int id) =>
        All.FirstOrDefault(listing => listing.Id == id);
}
