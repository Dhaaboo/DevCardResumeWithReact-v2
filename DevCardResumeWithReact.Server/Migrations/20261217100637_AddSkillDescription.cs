using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DevCardResumeWithReact.Server.Migrations;

/// <inheritdoc />
public partial class _20261217100637_AddSkillDescription : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "BlogPosts",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SortOrder = table.Column<int>(type: "int", nullable: false),
                Slug = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Excerpt = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Image = table.Column<string>(type: "nvarchar(max)", nullable: false),
                PublishedAgo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ReadTime = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Comments = table.Column<int>(type: "int", nullable: false),
                Body = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CodeLanguage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CodeText = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BlogPosts", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ContactMessages",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Service = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ReceivedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ContactMessages", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "PricingFeatures",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SortOrder = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Included = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PricingFeatures", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "PricingPackages",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SortOrder = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Price = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PricingPackages", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Projects",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SortOrder = table.Column<int>(type: "int", nullable: false),
                Slug = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Intro = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Client = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Image = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Website = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Categories = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Projects", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ResumeProfiles",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Summary = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Contact_Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Contact_Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Contact_Website = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Contact_Location = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ResumeProfiles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "SiteProfiles",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Bio = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Photo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                PhotoLarge = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ResumePhoto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SiteProfiles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Testimonials",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SortOrder = table.Column<int>(type: "int", nullable: false),
                Quote = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Image = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Testimonials", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "CaseStudies",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ProjectId = table.Column<int>(type: "int", nullable: false),
                Summary = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ClientDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Challenge = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Approach = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Requirements = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Testimonial_Quote = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Testimonial_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Testimonial_Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Testimonial_Image = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CaseStudies", x => x.Id);
                table.ForeignKey(
                    name: "FK_CaseStudies_Projects_ProjectId",
                    column: x => x.ProjectId,
                    principalTable: "Projects",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ResumeAwardEntries",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ResumeProfileId = table.Column<int>(type: "int", nullable: false),
                SortOrder = table.Column<int>(type: "int", nullable: false),
                Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Org = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Year = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ResumeAwardEntries", x => x.Id);
                table.ForeignKey(
                    name: "FK_ResumeAwardEntries_ResumeProfiles_ResumeProfileId",
                    column: x => x.ResumeProfileId,
                    principalTable: "ResumeProfiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ResumeEducationEntries",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ResumeProfileId = table.Column<int>(type: "int", nullable: false),
                SortOrder = table.Column<int>(type: "int", nullable: false),
                Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Org = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Period = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ResumeEducationEntries", x => x.Id);
                table.ForeignKey(
                    name: "FK_ResumeEducationEntries_ResumeProfiles_ResumeProfileId",
                    column: x => x.ResumeProfileId,
                    principalTable: "ResumeProfiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ResumeExperienceEntries",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ResumeProfileId = table.Column<int>(type: "int", nullable: false),
                SortOrder = table.Column<int>(type: "int", nullable: false),
                Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Org = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Period = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Highlights = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ResumeExperienceEntries", x => x.Id);
                table.ForeignKey(
                    name: "FK_ResumeExperienceEntries_ResumeProfiles_ResumeProfileId",
                    column: x => x.ResumeProfileId,
                    principalTable: "ResumeProfiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ResumeInterestEntries",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ResumeProfileId = table.Column<int>(type: "int", nullable: false),
                SortOrder = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ResumeInterestEntries", x => x.Id);
                table.ForeignKey(
                    name: "FK_ResumeInterestEntries_ResumeProfiles_ResumeProfileId",
                    column: x => x.ResumeProfileId,
                    principalTable: "ResumeProfiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ResumeLanguageEntries",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ResumeProfileId = table.Column<int>(type: "int", nullable: false),
                SortOrder = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Level = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ResumeLanguageEntries", x => x.Id);
                table.ForeignKey(
                    name: "FK_ResumeLanguageEntries_ResumeProfiles_ResumeProfileId",
                    column: x => x.ResumeProfileId,
                    principalTable: "ResumeProfiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ResumeProjectEntries",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ResumeProfileId = table.Column<int>(type: "int", nullable: false),
                SortOrder = table.Column<int>(type: "int", nullable: false),
                Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Tag = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ResumeProjectEntries", x => x.Id);
                table.ForeignKey(
                    name: "FK_ResumeProjectEntries_ResumeProfiles_ResumeProfileId",
                    column: x => x.ResumeProfileId,
                    principalTable: "ResumeProfiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ResumeSkillEntries",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ResumeProfileId = table.Column<int>(type: "int", nullable: false),
                SortOrder = table.Column<int>(type: "int", nullable: false),
                Kind = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ResumeSkillEntries", x => x.Id);
                table.ForeignKey(
                    name: "FK_ResumeSkillEntries_ResumeProfiles_ResumeProfileId",
                    column: x => x.ResumeProfileId,
                    principalTable: "ResumeProfiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "SkillGroups",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SiteProfileId = table.Column<int>(type: "int", nullable: false),
                SortOrder = table.Column<int>(type: "int", nullable: false),
                Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Icons = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SkillGroups", x => x.Id);
                table.ForeignKey(
                    name: "FK_SkillGroups_SiteProfiles_SiteProfileId",
                    column: x => x.SiteProfileId,
                    principalTable: "SiteProfiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "SocialLinks",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SiteProfileId = table.Column<int>(type: "int", nullable: false),
                SortOrder = table.Column<int>(type: "int", nullable: false),
                Label = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Icon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Href = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SocialLinks", x => x.Id);
                table.ForeignKey(
                    name: "FK_SocialLinks_SiteProfiles_SiteProfileId",
                    column: x => x.SiteProfileId,
                    principalTable: "SiteProfiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CaseMetrics",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CaseStudyId = table.Column<int>(type: "int", nullable: false),
                SortOrder = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Value = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Unit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CaseMetrics", x => x.Id);
                table.ForeignKey(
                    name: "FK_CaseMetrics_CaseStudies_CaseStudyId",
                    column: x => x.CaseStudyId,
                    principalTable: "CaseStudies",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_BlogPosts_Slug",
            table: "BlogPosts",
            column: "Slug",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CaseMetrics_CaseStudyId",
            table: "CaseMetrics",
            column: "CaseStudyId");

        migrationBuilder.CreateIndex(
            name: "IX_CaseStudies_ProjectId",
            table: "CaseStudies",
            column: "ProjectId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Projects_Slug",
            table: "Projects",
            column: "Slug",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ResumeAwardEntries_ResumeProfileId",
            table: "ResumeAwardEntries",
            column: "ResumeProfileId");

        migrationBuilder.CreateIndex(
            name: "IX_ResumeEducationEntries_ResumeProfileId",
            table: "ResumeEducationEntries",
            column: "ResumeProfileId");

        migrationBuilder.CreateIndex(
            name: "IX_ResumeExperienceEntries_ResumeProfileId",
            table: "ResumeExperienceEntries",
            column: "ResumeProfileId");

        migrationBuilder.CreateIndex(
            name: "IX_ResumeInterestEntries_ResumeProfileId",
            table: "ResumeInterestEntries",
            column: "ResumeProfileId");

        migrationBuilder.CreateIndex(
            name: "IX_ResumeLanguageEntries_ResumeProfileId",
            table: "ResumeLanguageEntries",
            column: "ResumeProfileId");

        migrationBuilder.CreateIndex(
            name: "IX_ResumeProjectEntries_ResumeProfileId",
            table: "ResumeProjectEntries",
            column: "ResumeProfileId");

        migrationBuilder.CreateIndex(
            name: "IX_ResumeSkillEntries_ResumeProfileId",
            table: "ResumeSkillEntries",
            column: "ResumeProfileId");

        migrationBuilder.CreateIndex(
            name: "IX_SkillGroups_SiteProfileId",
            table: "SkillGroups",
            column: "SiteProfileId");

        migrationBuilder.CreateIndex(
            name: "IX_SocialLinks_SiteProfileId",
            table: "SocialLinks",
            column: "SiteProfileId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "BlogPosts");

        migrationBuilder.DropTable(
            name: "CaseMetrics");

        migrationBuilder.DropTable(
            name: "ContactMessages");

        migrationBuilder.DropTable(
            name: "PricingFeatures");

        migrationBuilder.DropTable(
            name: "PricingPackages");

        migrationBuilder.DropTable(
            name: "ResumeAwardEntries");

        migrationBuilder.DropTable(
            name: "ResumeEducationEntries");

        migrationBuilder.DropTable(
            name: "ResumeExperienceEntries");

        migrationBuilder.DropTable(
            name: "ResumeInterestEntries");

        migrationBuilder.DropTable(
            name: "ResumeLanguageEntries");

        migrationBuilder.DropTable(
            name: "ResumeProjectEntries");

        migrationBuilder.DropTable(
            name: "ResumeSkillEntries");

        migrationBuilder.DropTable(
            name: "SkillGroups");

        migrationBuilder.DropTable(
            name: "SocialLinks");

        migrationBuilder.DropTable(
            name: "Testimonials");

        migrationBuilder.DropTable(
            name: "CaseStudies");

        migrationBuilder.DropTable(
            name: "ResumeProfiles");

        migrationBuilder.DropTable(
            name: "SiteProfiles");

        migrationBuilder.DropTable(
            name: "Projects");
    }
}
