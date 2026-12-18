using WebApplication1.DTOs;
using WebApplication1.Entities;

namespace WebApplication1.Services;

public interface IBrandService
{
    Task<BrandEntity> AddAsync(BrandCreateDto dto);
}
