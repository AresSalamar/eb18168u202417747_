using Humanizer;
using Microsoft.EntityFrameworkCore;
namespace Repsol.ServiceStations.u202417747.Shared.Infrastructure.Persistence.Configuration;

/// <summary>Applies the physical naming convention to relational objects.</summary>
public static class ModelBuilderExtensions
{
    /// <summary>Converts table names to plural snake case and other identifiers to snake case.</summary>
    /// <param name="builder">The current model builder.</param>
    public static void UsePhysicalNaming(this ModelBuilder builder)
    {
        foreach (var entity in builder.Model.GetEntityTypes())
        {
            // Owned value objects share their owner's table and primary key.
            if (entity.IsOwned()) continue;
            var table = entity.GetTableName();
            if (!string.IsNullOrEmpty(table))
                entity.SetTableName(table.Pluralize(false).Underscore());
            foreach (var property in entity.GetProperties())
            {
                var column = property.GetColumnName();
                if (!string.IsNullOrEmpty(column)) property.SetColumnName(column.Underscore());
            }
            foreach (var key in entity.GetKeys())
            {
                var name = key.GetName();
                if (!string.IsNullOrEmpty(name)) key.SetName(name.Underscore());
            }
            foreach (var foreignKey in entity.GetForeignKeys())
            {
                var name = foreignKey.GetConstraintName();
                if (!string.IsNullOrEmpty(name)) foreignKey.SetConstraintName(name.Underscore());
            }
            foreach (var index in entity.GetIndexes())
            {
                var name = index.GetDatabaseName();
                if (!string.IsNullOrEmpty(name)) index.SetDatabaseName(name.Underscore());
            }
        }
    }
}
