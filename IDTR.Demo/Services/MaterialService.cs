using IDTR.Demo.Data;
using IDTR.Demo.Models;
using Microsoft.EntityFrameworkCore;

namespace IDTR.Demo.Services;

public sealed class MaterialService(IDbContextFactory<AppDbContext> dbContextFactory)
{
    public async Task<List<Material>> GetAllAsync()
    {
        await using var dbContext = await dbContextFactory.CreateDbContextAsync();
        return await dbContext.Materials.AsNoTracking().OrderBy(item => item.Name).ToListAsync();
    }

    public async Task SaveAsync(Material material)
    {
        await using var dbContext = await dbContextFactory.CreateDbContextAsync();

        if (material.Id == 0)
            dbContext.Materials.Add(material);
        else
            dbContext.Materials.Update(material);

        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var dbContext = await dbContextFactory.CreateDbContextAsync();
        var material = await dbContext.Materials.FindAsync(id);
        if (material is null)
            return;

        dbContext.Materials.Remove(material);
        await dbContext.SaveChangesAsync();
    }
}
