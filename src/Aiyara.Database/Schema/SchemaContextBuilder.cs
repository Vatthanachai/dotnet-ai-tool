using System.Text;
using Aiyara.Database.Schema.Models;

namespace Aiyara.Database.Schema;

public sealed class SchemaContextBuilder
{
    private readonly QueryLanguageSelector _languageSelector = new();

    public string Build(SchemaSnapshot snapshot, DatabaseType dbType)
    {
        StringBuilder sb = new();
        sb.AppendLine($"Database type: {dbType}");
        sb.AppendLine($"Query language: {_languageSelector.GetLanguageLabel(dbType)}");
        sb.AppendLine($"Schema captured: {snapshot.CapturedUtc:yyyy-MM-dd HH:mm:ss} UTC");
        if (snapshot.IsPartial)
        {
            sb.AppendLine("Note: schema is partially loaded (lazy mode).");
        }
        sb.AppendLine();

        foreach (SchemaEntity entity in snapshot.Entities)
        {
            sb.AppendLine(FormatEntity(entity));
        }
        return sb.ToString().TrimEnd();
    }

    private static string FormatEntity(SchemaEntity entity)
    {
        StringBuilder sb = new();
        string kind = entity.EntityKind switch
        {
            SchemaEntityKind.Table => "TABLE",
            SchemaEntityKind.Collection => "COLLECTION",
            SchemaEntityKind.NodeLabel => "NODE",
            SchemaEntityKind.RelationshipType => "RELATIONSHIP",
            _ => entity.EntityKind.ToString().ToUpperInvariant()
        };
        sb.AppendLine($"{kind}: {entity.Name}");

        foreach (SchemaField field in entity.Fields)
        {
            string pk = field.IsPrimaryKey ? " PK" : string.Empty;
            string nullable = field.IsNullable ? " NULL" : " NOT NULL";
            string def = field.DefaultValue is not null ? $" DEFAULT {field.DefaultValue}" : string.Empty;
            sb.AppendLine($"  {field.Name}  {field.DataType}{nullable}{pk}{def}");
        }

        foreach (SchemaRelationship rel in entity.Relationships)
        {
            sb.AppendLine($"  FK: {string.Join(", ", rel.FromFields)} → {rel.ToEntity}({string.Join(", ", rel.ToFields)})");
        }

        foreach (SchemaIndex idx in entity.Indexes)
        {
            string unique = idx.IsUnique ? " UNIQUE" : string.Empty;
            sb.AppendLine($"  INDEX{unique}: {idx.Name} ({string.Join(", ", idx.IndexedFields)})");
        }
        return sb.ToString().TrimEnd();
    }
}