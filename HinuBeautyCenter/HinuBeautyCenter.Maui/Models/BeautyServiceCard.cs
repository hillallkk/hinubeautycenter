namespace HinuBeautyCenter.Maui.Models;

public class BeautyServiceCard(string icon, string name, string description, string duration, string price)
{
    public string Icon { get; } = icon;
    public string Name { get; } = name;
    public string Description { get; } = description;
    public string Duration { get; } = duration;
    public string Price { get; } = price;
    public string Summary => $"{Duration} · {Price}";
}
