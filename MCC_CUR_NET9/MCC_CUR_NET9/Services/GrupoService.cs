using MCC_CUR_NET9.Dados;
using MCC_CUR_NET9.Models;
using Microsoft.EntityFrameworkCore;

namespace MCC_CUR_NET9.Services;

public interface IGrupoService
{
    List<Grupo> GetAllGrupos();
    Task<List<Grupo>> GetAllGruposAsync();
    Task<List<Grupo>> GetGruposPorCursilhoAsync(int cursilhoId);
    Task SaveGrupoAsync(Grupo grupo);
    Task DeleteGrupoAsync(int grupoId);
}

public class GrupoService : IGrupoService
{
    private readonly IDbContextFactory<CursilhoDbContext> _contextFactory;

    public GrupoService(IDbContextFactory<CursilhoDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public List<Grupo> GetAllGrupos()
    {
        using var context = _contextFactory.CreateDbContext();
        return context.Grupos
            .Include(g => g.Cursilho)
            .OrderBy(g => g.Nome)
            .ToList();
    }

    public async Task<List<Grupo>> GetAllGruposAsync()
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Grupos
            .Include(g => g.Cursilho)
            .OrderBy(g => g.Nome)
            .ToListAsync();
    }

    public async Task<List<Grupo>> GetGruposPorCursilhoAsync(int cursilhoId)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Grupos
            .Include(g => g.Cursilho)
            .Where(g => g.CursilhoId == cursilhoId)
            .OrderBy(g => g.Nome)
            .ToListAsync();
    }

    public async Task SaveGrupoAsync(Grupo grupo)
    {
        using var context = await _contextFactory.CreateDbContextAsync();

        if (grupo.GrupoId == 0)
            context.Grupos.Add(grupo);
        else
            context.Grupos.Update(grupo);

        await context.SaveChangesAsync();
    }

    public async Task DeleteGrupoAsync(int grupoId)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        var grupo = await context.Grupos.FindAsync(grupoId);
        if (grupo != null)
        {
            context.Grupos.Remove(grupo);
            await context.SaveChangesAsync();
        }
    }
}
