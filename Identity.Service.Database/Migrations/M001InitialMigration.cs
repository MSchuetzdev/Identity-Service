using FluentMigrator;

namespace Identity.Service.Database.Migrations;

[Migration(1771178148)]
public class M001InitialMigration : Migration
{
    public override void Up()
    {
        Execute.Sql("CREATE EXTENSION IF NOT EXISTS \"uuid-ossp\";"); 
        
        Create.Table("persons")
            .WithColumn("id").AsGuid().NotNullable().PrimaryKey().WithDefault(SystemMethods.NewGuid)
            .WithColumn("first_name").AsString().NotNullable()
            .WithColumn("last_name").AsString().NotNullable()
            .WithColumn("email").AsString().NotNullable()
            .WithColumn("phone_number").AsString().NotNullable();
    }

    public override void Down()
    {
        throw new NotImplementedException();
    }
}