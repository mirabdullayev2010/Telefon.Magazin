namespace TelefonMagazin.Domain.Entities;

public class Phone
{
    public long Id { get; set; }
    public string Name { get; set; } = default!;
    public decimal Price { get; set; }
    public string Brand { get; set; } = default!;
    public int Stock { get; set; }
}