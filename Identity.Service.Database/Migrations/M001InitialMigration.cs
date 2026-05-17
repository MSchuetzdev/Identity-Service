using System;
using System.Data;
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
            .WithColumn("email").AsString().NotNullable().Unique()
            .WithColumn("phone_number").AsString().NotNullable();

        Create.Table("organizations")
            .WithColumn("id").AsGuid().NotNullable().PrimaryKey().WithDefault(SystemMethods.NewGuid)
            .WithColumn("name").AsString().NotNullable();

        Create.Table("organization_persons")
            .WithColumn("id").AsGuid().NotNullable().PrimaryKey().WithDefault(SystemMethods.NewGuid)
            .WithColumn("organization_id").AsGuid().NotNullable().ForeignKey("organizations", "id")
            .OnDeleteOrUpdate(Rule.Cascade)
            .WithColumn("person_id").AsGuid().NotNullable().ForeignKey("persons", "id")
            .OnDeleteOrUpdate(Rule.Cascade);

        Create.Table("organization_business_hours")
            .WithColumn("id").AsGuid().PrimaryKey()
            .WithColumn("organization_id").AsGuid().NotNullable()
            .ForeignKey("organizations", "id")
            .OnDeleteOrUpdate(Rule.Cascade)
            .WithColumn("weekday").AsInt16().NotNullable()
            .WithColumn("start_time").AsTime().NotNullable()
            .WithColumn("end_time").AsTime().NotNullable();
    }

    public override void Down()
    {
        throw new NotImplementedException();
    }
}