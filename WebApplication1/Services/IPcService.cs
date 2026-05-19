using WebApplication1.DTOs;

namespace WebApplication1.Services;

public interface IPcService
{
    Task<IEnumerable<PcGetDto>> GetAllAsync();
    Task<IEnumerable<PcComponentDto>?> GetComponentsAsync(int id);
    Task<PcGetDto> CreateAsync(PcCreateDto dto);
    Task<bool> UpdateAsync(int id, PcUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}