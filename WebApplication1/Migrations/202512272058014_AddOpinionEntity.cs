namespace WebApplication1.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddOpinionEntity : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Opinions",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        StudentId = c.String(nullable: false, maxLength: 128),
                        MentorId = c.String(nullable: false, maxLength: 128),
                        Content = c.String(nullable: false, maxLength: 2000),
                        Rating = c.Int(),
                        Status = c.Int(nullable: false),
                        Timestamp = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.MentorId, cascadeDelete: false)
                .ForeignKey("dbo.AspNetUsers", t => t.StudentId, cascadeDelete: false)
                .Index(t => t.StudentId)
                .Index(t => t.MentorId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Opinions", "StudentId", "dbo.AspNetUsers");
            DropForeignKey("dbo.Opinions", "MentorId", "dbo.AspNetUsers");
            DropIndex("dbo.Opinions", new[] { "MentorId" });
            DropIndex("dbo.Opinions", new[] { "StudentId" });
            DropTable("dbo.Opinions");
        }
    }
}
