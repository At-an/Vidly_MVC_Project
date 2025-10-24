namespace Vidly.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PopulateDateOfBirthCorrectlyForCustomers : DbMigration
    {
        public override void Up()
        {
            Sql("UPDATE Customers SET DateOfBirth = '1990-05-15 14:20:00' WHERE Id = 1;");
        }
        
        public override void Down()
        {
        }
    }
}
