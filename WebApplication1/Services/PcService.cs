using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.DTOs;
using WebApplication1.Models;

namespace WebApplication1.Services;

public class PcService : IPcService
{
    private readonly AppDbContext _context;

    public PcService(AppDbContext context)
    {
        _context = context;
    }
    
    public async Task<IEnumerable<PcGetDto>> GetAllAsync()
    {
        return await _context.Pcs
            .Select(p => new PcGetDto
            {
                Id = p.Id,
                Name = p.Name,
                Weight = p.Weight,
                Warranty = p.Warranty,
                CreatedAt = p.CreatedAt,
                Stock = p.Stock
            })
            .ToListAsync();
    }
    
    public async Task<IEnumerable<PcComponentDto>?> GetComponentsAsync(int id)
    {
        var pcExists = await _context.Pcs
            .AnyAsync(p => p.Id == id);

        if (!pcExists)
            return null;

        return await _context.PcComponents
            .Where(pc => pc.PcId == id)
            .Include(pc => pc.Component)
            .Select(pc => new PcComponentDto
            {
                Code = pc.Component.Code,
                Name = pc.Component.Name,
                Amount = pc.Amount
            })
            .ToListAsync();
    }
    
    public async Task<PcGetDto> CreateAsync(PcCreateDto dto)
    {
        var pc = new Pc
        {
            Name = dto.Name,
            Weight = dto.Weight,
            Warranty = dto.Warranty,
            CreatedAt = dto.CreatedAt,
            Stock = dto.Stock
        };

        _context.Pcs.Add(pc);
        await _context.SaveChangesAsync();

        return new PcGetDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }

    public async Task<bool> UpdateAsync(int id, PcUpdateDto dto)
    {
        var pc = await _context.Pcs.FindAsync(id);

        if (pc == null)
            return false;

        pc.Name = dto.Name;
        pc.Weight = dto.Weight;
        pc.Warranty = dto.Warranty;
        pc.CreatedAt = dto.CreatedAt;
        pc.Stock = dto.Stock;

        await _context.SaveChangesAsync();
        return true;
    }
    
    public async Task<bool> DeleteAsync(int id)
    {
        var pc = await _context.Pcs
            .Include(p => p.PcComponents)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pc == null)
            return false;

        _context.Pcs.Remove(pc);

        await _context.SaveChangesAsync();
        return true;
    }
}