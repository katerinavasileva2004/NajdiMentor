namespace WebApplication1.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveSubjectFromMentorContact : DbMigration
    {
        public override void Up()
        {
            // Add the new SubjectName column first
            AddColumn("dbo.MentorContacts", "SubjectName", c => c.String());

            // Safe, conditional SQL to drop any FK/index/column variant that might exist
            Sql(@"
-- Drop FK if present (both potential FK name variants)
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_dbo.MentorContacts_dbo.Subjects_Subject_Id')
    ALTER TABLE dbo.MentorContacts DROP CONSTRAINT [FK_dbo.MentorContacts_dbo.Subjects_Subject_Id];

IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_dbo.MentorContacts_dbo.Subjects_SubjectId')
    ALTER TABLE dbo.MentorContacts DROP CONSTRAINT [FK_dbo.MentorContacts_dbo.Subjects_SubjectId];

-- Drop index if present (both potential names)
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Subject_Id' AND object_id = OBJECT_ID(N'dbo.MentorContacts', N'U'))
    DROP INDEX [IX_Subject_Id] ON dbo.MentorContacts;

IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_SubjectId' AND object_id = OBJECT_ID(N'dbo.MentorContacts', N'U'))
    DROP INDEX [IX_SubjectId] ON dbo.MentorContacts;

-- Drop the Subject column if present (both naming conventions)
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.MentorContacts') AND name = 'Subject_Id')
    BEGIN
        -- remove any default constraint on that column first
        DECLARE @df nvarchar(128);
        SELECT @df = name FROM sys.default_constraints
        WHERE parent_object_id = object_id(N'dbo.MentorContacts') AND col_name(parent_object_id, parent_column_id) = 'Subject_Id';
        IF @df IS NOT NULL
            EXEC('ALTER TABLE [dbo].[MentorContacts] DROP CONSTRAINT [' + @df + ']');
        ALTER TABLE dbo.MentorContacts DROP COLUMN [Subject_Id];
    END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.MentorContacts') AND name = 'SubjectId')
    BEGIN
        DECLARE @df2 nvarchar(128);
        SELECT @df2 = name FROM sys.default_constraints
        WHERE parent_object_id = object_id(N'dbo.MentorContacts') AND col_name(parent_object_id, parent_column_id) = 'SubjectId';
        IF @df2 IS NOT NULL
            EXEC('ALTER TABLE [dbo].[MentorContacts] DROP CONSTRAINT [' + @df2 + ']');
        ALTER TABLE dbo.MentorContacts DROP COLUMN [SubjectId];
    END
");
        }

        public override void Down()
        {
            AddColumn("dbo.MentorContacts", "SubjectId", c => c.Int());
            CreateIndex("dbo.MentorContacts", "SubjectId");
            AddForeignKey("dbo.MentorContacts", "SubjectId", "dbo.Subjects", "Id");
        }
    }
}
