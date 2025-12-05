using System.Numerics;
using TelefonMagazin.Shared.DTOs;

namespace TelefonMagazin.Domain.Interfaces;

public interface IPhoneService
{
    Task<PhoneForResultDto> CreateAsync(PhoneForCreateDto dto);
    Task<PhoneForResultDto?> GetByIdAsync(long id);
    Task<IEnumerable<PhoneForResultDto>> GetAllAsync();
    Task<PhoneForResultDto> UpdateAsync(PhoneForUpdateDto dto);
    Task<bool> DeleteAsync(long id);
}