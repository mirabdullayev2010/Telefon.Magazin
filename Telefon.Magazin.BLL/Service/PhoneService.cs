using TelefonMagazin.Domain.Entities;
using TelefonMagazin.Domain.Interfaces;
using TelefonMagazin.Shared.DTOs;

namespace TelefonMagazin.Service.Services;

public class PhoneService : IPhoneService
{
    private readonly List<Phone> _phones = new();

    public async Task<PhoneForResultDto> CreateAsync(PhoneForCreateDto dto)
    {
        var phone = new Phone
        {
            Id = _phones.Count + 1,
            Name = dto.Name,
            Price = dto.Price,
        };

        _phones.Add(phone);

        return await Task.FromResult(ToResultDto(phone));
    }

    public async Task<PhoneForResultDto?> GetByIdAsync(long id)
    {
        var phone = _phones.FirstOrDefault(x => x.Id == id);
        return await Task.FromResult(phone is null ? null : ToResultDto(phone));
    }

    public async Task<IEnumerable<PhoneForResultDto>> GetAllAsync()
    {
        return await Task.FromResult(_phones.Select(ToResultDto));
    }

    public async Task<PhoneForResultDto> UpdateAsync(PhoneForUpdateDto dto)
    {
        var existing = _phones.FirstOrDefault(x => x.Id == dto.Id);
        if (existing is null)
            throw new Exception("Phone not found");

        existing.Name = dto.Name;
        existing.Price = dto.Price;
        existing.Brand = dto.Brand;
        existing.Stock = dto.Stock;

        return await Task.FromResult(ToResultDto(existing));
    }

    public async Task<bool> DeleteAsync(long id)
    {
        var phone = _phones.FirstOrDefault(x => x.Id == id);
        if (phone is null) return false;

        _phones.Remove(phone);
        return true;
    }

    private PhoneForResultDto ToResultDto(Phone phone)
    {
        return new PhoneForResultDto
        {
            Id = phone.Id,
            Name = phone.Name,
            Price = phone.Price,
        };
    }
}