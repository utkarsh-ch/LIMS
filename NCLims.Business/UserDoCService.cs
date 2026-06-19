using Ardalis.GuardClauses;
using Microsoft.EntityFrameworkCore;
using NCLims.Data;
using NCLims.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NCLims.Business;

public interface IUserDoCService
{
    Task UpsertUserDoCs(List<UserDoC> userDoCs);
    Task<List<UserDoC>> GetUserDoCs(int userId);
    Task<List<DoCType>> GetDoCTypes();
}

public class UserDoCService : IUserDoCService
{
    private readonly INCLimsContextFactory _ctxFactory;
    public UserDoCService(INCLimsContextFactory ctxFactory)
    {
        Guard.Against.Null(ctxFactory, nameof(ctxFactory));

        _ctxFactory = ctxFactory;
    }

    public async Task UpsertUserDoCs(List<UserDoC> userDoCs)
    {
        await using var ctx = _ctxFactory.Create;

        foreach (var userDoc in userDoCs)
        {
            if (userDoc.Id == 0)
            {
                ctx.UserDoCs.Add(userDoc);
            }
            else
            {
                var existingUserDoC = ctx.UserDoCs.Single(ud => ud.Id == userDoc.Id);
                existingUserDoC.ExpirationDate = userDoc.ExpirationDate;
                existingUserDoC.EffectiveDate = userDoc.EffectiveDate;
                existingUserDoC.DoCTypeId = userDoc.DoCTypeId;
                existingUserDoC.Deleted = userDoc.Deleted;

                ctx.UserDoCs.Update(existingUserDoC);
            }
        }

        await ctx.SaveChangesAsync();
    }
    public async Task<List<UserDoC>> GetUserDoCs(int userId)
    {
        await using var ctx = _ctxFactory.Create;

        var existingUserDocs = ctx.UserDoCs.Where(x => x.UserId == userId).ToList();

        return existingUserDocs;
    }
    public async Task<List<DoCType>> GetDoCTypes()
    {
        await using var ctx = _ctxFactory.Create;

        var docTypes = ctx.DoCTypes.ToList();

        return docTypes;
    }
}