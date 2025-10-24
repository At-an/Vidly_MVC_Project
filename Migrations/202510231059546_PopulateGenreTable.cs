namespace Vidly.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PopulateGenreTable : DbMigration
    {
        public override void Up()
        {
            Sql("INSERT INTO Genres(Id, Name) VALUES (1, 'Fantasy')");
            Sql("INSERT INTO Genres(Id, Name) VALUES (2, 'Comedy')");
            Sql("INSERT INTO Genres(Id, Name) VALUES (3, 'Action')");
            Sql("INSERT INTO Genres(Id, Name) VALUES (4, 'Fiction')");
            Sql("INSERT INTO Genres(Id, Name) VALUES (5, 'Adventure')");
            Sql("INSERT INTO Genres(Id, Name) VALUES (6, 'Romanse')");
            
        }
        
        public override void Down()
        {
        }
    }
}
