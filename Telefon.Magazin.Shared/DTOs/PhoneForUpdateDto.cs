namespace TelefonMagazin.Shared.DTOs;

public class PhoneForUpdateDto
{
    public string Name { get; set; } = default!;
    public decimal Price { get; set; }
    public string Brand { get; set; } = default!;
    public int Stock { get; set; }
    public long Id { get; set; }
}