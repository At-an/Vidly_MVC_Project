namespace Vidly.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PopulateDateOfBirthOnCustomerTable : DbMigration
    {
        public override void Up()
        {
            Sql("UPDATE Customers SET DateOfBirth='18/10/1997' where id=1 ");
            Sql("UPDATE Customers SET DateOfBirth='08/08/1999' where id=2 ");
        }
        
        public override void Down()
        {
        }
    }
}
