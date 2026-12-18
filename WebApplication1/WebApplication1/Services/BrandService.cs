using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.DTOs;
using WebApplication1.Entities;

namespace WebApplication1.Services;

public class BrandService : IBrandService
{
    private readonly AppDbContext _context;

    public BrandService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<BrandEntity> AddAsync(BrandCreateDto dto)
    {
        var normalizedName = dto.Name.Trim();
        if (string.IsNullOrWhiteSpace(normalizedName))
        {
            throw new ArgumentException("Назва бренду не може бути порожньою.", nameof(dto));
        }

        var exists = await _context.Brands
            .AnyAsync(b => b.Name.ToLower() == normalizedName.ToLower());

        if (exists)
        {
            throw new InvalidOperationException($"Бренд '{normalizedName}' уже існує.");
        }

        var entity = new BrandEntity
        {
            Name = normalizedName
        };

        _context.Brands.Add(entity);
        await _context.SaveChangesAsync();

        return entity;
    }
}
