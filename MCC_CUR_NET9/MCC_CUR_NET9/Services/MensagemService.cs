using MCC_CUR_NET9.Dados;
using MCC_CUR_NET9.Models;
using Microsoft.EntityFrameworkCore;

namespace MCC_CUR_NET9.Services;

public interface IMensagemService
{
    Task<List<Mensagem>> GetAllMensagensAsync();
    Task SaveMensagemAsync(Mensagem mensagem);
    Task<bool> PossuiResponsaveisAsync(int mensagemId);
    Task DeleteMensagemAsync(int mensagemId);
}

public class MensagemService : IMensagemService
{
    private readonly IDbContextFactory<CursilhoDbContext> _contextFactory;

    public MensagemService(IDbContextFactory<CursilhoDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<Mensagem>> GetAllMensagensAsync()
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Mensagens
            .OrderBy(m => m.NomeMensagem)
            .ToListAsync();
    }

    public async Task SaveMensagemAsync(Mensagem mensagem)
    {
        using var context = await _contextFactory.CreateDbContextAsync();

        if (mensagem.MensagemId == 0)
            context.Mensagens.Add(mensagem);
        else
            context.Mensagens.Update(mensagem);

        await context.SaveChangesAsync();
    }

    public async Task<bool> PossuiResponsaveisAsync(int mensagemId)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Responsaveis.AnyAsync(r => r.MensagemId == mensagemId);
    }

    public async Task DeleteMensagemAsync(int mensagemId)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        await using var transaction = await context.Database.BeginTransactionAsync();
        if (await context.Responsaveis.AnyAsync(r => r.MensagemId == mensagemId))
            throw new InvalidOperationException("Não é possível excluir: existem responsáveis associados.");
        var mensagem = await context.Mensagens.FindAsync(mensagemId);
        if (mensagem != null)
        {
            context.Mensagens.Remove(mensagem);
            await context.SaveChangesAsync();
        }
        await transaction.CommitAsync();
    }
}
