using PcManager.DTOs;

namespace PcManager.Services;

public interface IPcService
{
    Task<IEnumerable<PcListDto>> GetAllAsync();
    Task<PcDetailDto?> GetByIdWithComponentsAsync(int id);
    Task<PcListDto> CreateAsync(CreatePcDto dto);
    Task<bool> UpdateAsync(int id, UpdatePcDto dto);
    Task<bool> DeleteAsync(int id);
}
