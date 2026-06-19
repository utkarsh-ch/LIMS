DECLARE @sql NVARCHAR(max)=''

SELECT @SQL += 'Alter table ' + Quotename(table_catalog)
               + '.' + Quotename(table_schema) + '.'
               + Quotename(TABLE_NAME) + '  DROP column '
               + Quotename(column_name) + ';'
FROM   information_schema.columns where COLUMN_NAME = 'oldId' -- Here alone mention 
                                                             --the Column to be removed

EXEC Sp_executesql @sql 
