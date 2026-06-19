using Microsoft.EntityFrameworkCore.Metadata;
using NCLims.Models;
using System;
using System.Linq.Expressions;
using System.Reflection;

namespace NCLims.Data.Utilities;

public static class SoftDeleteQueryExtension
{
    public static void AddSoftDeleteQueryFilter(
        this IMutableEntityType entityData)
    {
        var methodToCall = typeof(SoftDeleteQueryExtension)
            .GetMethod(nameof(GetSoftDeleteFilter),
                BindingFlags.NonPublic | BindingFlags.Static)
            .MakeGenericMethod(entityData.ClrType);
        var filter = methodToCall.Invoke(null, new object[] { });
        entityData.SetQueryFilter((LambdaExpression)filter);
        entityData.AddIndex(entityData.
            FindProperty("Deleted"));
    }

    private static LambdaExpression GetSoftDeleteFilter<TEntity>()
        where TEntity : BaseModel
    {
        Expression<Func<TEntity, bool>> filter = x => !x.Deleted;
        return filter;
    }
}