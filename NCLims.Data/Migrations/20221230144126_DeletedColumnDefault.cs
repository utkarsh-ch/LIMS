using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class DeletedColumnDefault : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop default constraint on Deleted columns
            migrationBuilder.Sql(@"
                DECLARE @sql NVARCHAR(MAX) = N'';

                SELECT @sql += N'ALTER TABLE ' + t + ' DROP CONSTRAINT ' + c + ';'
                FROM
                (
                  SELECT t = QUOTENAME(s.name) + '.' + QUOTENAME(t.name), 
                    c = QUOTENAME(d.name)
                  FROM sys.tables AS t
                  INNER JOIN sys.schemas AS s
                  ON t.[schema_id] = s.[schema_id]
                  INNER JOIN sys.columns AS c
                  ON t.[object_id] = c.[object_id]
                  INNER JOIN sys.default_constraints AS d
                  ON d.parent_object_id = t.[object_id]
                  AND d.parent_column_id = c.column_id
                  WHERE c.name = N'Deleted'
                ) AS x;

                EXEC sp_executesql @sql;
            ");

            migrationBuilder.Sql(@"
                DECLARE @sql NVARCHAR(MAX) = N'';

                SELECT @sql += N'ALTER TABLE ' + t + ' ADD DEFAULT (0) FOR [DELETED];'
                FROM
                (
                  SELECT t = QUOTENAME(s.name) + '.' + QUOTENAME(t.name)
                  FROM sys.tables AS t
                  INNER JOIN sys.schemas AS s
                  ON t.[schema_id] = s.[schema_id]
                  INNER JOIN sys.columns AS c
                  ON t.[object_id] = c.[object_id]
                  WHERE c.name = N'Deleted'
                ) AS x;

                --PRINT @sql;
                EXEC sp_executesql @sql;
        ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
