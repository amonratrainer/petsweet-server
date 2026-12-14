using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PetSweet.Migrations;

/// <inheritdoc />
public partial class _20261213103650_Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Kinds",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                SortIndex = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Kinds", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Provinces",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Provinces", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Roles",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                DisplayName = table.Column<string>(type: "text", nullable: false),
                Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                NormalizedName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Roles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                PasswordHash = table.Column<string>(type: "text", nullable: true),
                SecurityStamp = table.Column<string>(type: "text", nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                PhoneNumber = table.Column<string>(type: "text", nullable: true),
                PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AspNetRoleClaims",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                RoleId = table.Column<Guid>(type: "uuid", nullable: false),
                ClaimType = table.Column<string>(type: "text", nullable: true),
                ClaimValue = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetRoleClaims_Roles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "Roles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserClaims",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                ClaimType = table.Column<string>(type: "text", nullable: true),
                ClaimValue = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetUserClaims_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserLogins",
            columns: table => new
            {
                LoginProvider = table.Column<string>(type: "text", nullable: false),
                ProviderKey = table.Column<string>(type: "text", nullable: false),
                ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                UserId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                table.ForeignKey(
                    name: "FK_AspNetUserLogins_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserRoles",
            columns: table => new
            {
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                RoleId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                table.ForeignKey(
                    name: "FK_AspNetUserRoles_Roles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "Roles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_AspNetUserRoles_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserTokens",
            columns: table => new
            {
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                LoginProvider = table.Column<string>(type: "text", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                Value = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                table.ForeignKey(
                    name: "FK_AspNetUserTokens_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Entries",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Date = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                KindId = table.Column<Guid>(type: "uuid", nullable: false),
                ProvinceId = table.Column<int>(type: "integer", nullable: false),
                IsEnabled = table.Column<bool>(type: "boolean", nullable: false),
                Headline = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                Text = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Entries", x => x.Id);
                table.ForeignKey(
                    name: "FK_Entries_Kinds_KindId",
                    column: x => x.KindId,
                    principalTable: "Kinds",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Entries_Provinces_ProvinceId",
                    column: x => x.ProvinceId,
                    principalTable: "Provinces",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Entries_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Messages",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Date = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                SenderId = table.Column<Guid>(type: "uuid", nullable: false),
                ReceiverId = table.Column<Guid>(type: "uuid", nullable: false),
                EntryId = table.Column<Guid>(type: "uuid", nullable: false),
                Text = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Messages", x => x.Id);
                table.ForeignKey(
                    name: "FK_Messages_Entries_EntryId",
                    column: x => x.EntryId,
                    principalTable: "Entries",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Messages_Users_ReceiverId",
                    column: x => x.ReceiverId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Messages_Users_SenderId",
                    column: x => x.SenderId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.InsertData(
            table: "Kinds",
            columns: new[] { "Id", "Name", "SortIndex" },
            values: new object[,]
            {
                { new Guid("4e183ca9-6fb6-43b7-bce9-99cb6a2e1584"), "Köpek", 2 },
                { new Guid("8835b985-7613-4573-a5fc-a34a7e89a499"), "Kedi", 1 },
                { new Guid("b285086c-19e4-4b45-9dd9-bb289d882565"), "Kuş", 3 }
            });

        migrationBuilder.InsertData(
            table: "Provinces",
            columns: new[] { "Id", "Name" },
            values: new object[,]
            {
                { 1, "Adana" },
                { 2, "Adıyaman" },
                { 3, "Afyonkarahisar" },
                { 4, "Ağrı" },
                { 5, "Amasya" },
                { 6, "Ankara" },
                { 7, "Antalya" },
                { 8, "Artvin" },
                { 9, "Aydın" },
                { 10, "Balıkesir" },
                { 11, "Bilecik" },
                { 12, "Bingöl" },
                { 13, "Bitlis" },
                { 14, "Bolu" },
                { 15, "Burdur" },
                { 16, "Bursa" },
                { 17, "Çanakkale" },
                { 18, "Çankırı" },
                { 19, "Çorum" },
                { 20, "Denizli" },
                { 21, "Diyarbakır" },
                { 22, "Edirne" },
                { 23, "Elazığ" },
                { 24, "Erzincan" },
                { 25, "Erzurum" },
                { 26, "Eskişehir" },
                { 27, "Gaziantep" },
                { 28, "Giresun" },
                { 29, "Gümüşhane" },
                { 30, "Hakkari" },
                { 31, "Hatay" },
                { 32, "Isparta" },
                { 33, "Mersin" },
                { 34, "İstanbul" },
                { 35, "İzmir" },
                { 36, "Kars" },
                { 37, "Kastamonu" },
                { 38, "Kayseri" },
                { 39, "Kırklareli" },
                { 40, "Kırşehir" },
                { 41, "Kocaeli" },
                { 42, "Konya" },
                { 43, "Kütahya" },
                { 44, "Malatya" },
                { 45, "Manisa" },
                { 46, "Kahramanmaraş" },
                { 47, "Mardin" },
                { 48, "Muğla" },
                { 49, "Muş" },
                { 50, "Nevşehir" },
                { 51, "Niğde" },
                { 52, "Ordu" },
                { 53, "Rize" },
                { 54, "Sakarya" },
                { 55, "Samsun" },
                { 56, "Siirt" },
                { 57, "Sinop" },
                { 58, "Sivas" },
                { 59, "Tekirdağ" },
                { 60, "Tokat" },
                { 61, "Trabzon" },
                { 62, "Tunceli" },
                { 63, "Şanlıurfa" },
                { 64, "Uşak" },
                { 65, "Van" },
                { 66, "Yozgat" },
                { 67, "Zonguldak" },
                { 68, "Aksaray" },
                { 69, "Bayburt" },
                { 70, "Karaman" },
                { 71, "Kırıkkale" },
                { 72, "Batman" },
                { 73, "Şırnak" },
                { 74, "Bartın" },
                { 75, "Ardahan" },
                { 76, "Iğdır" },
                { 77, "Yalova" },
                { 78, "Karabük" },
                { 79, "Kilis" },
                { 80, "Osmaniye" },
                { 81, "Düzce" }
            });

        migrationBuilder.CreateIndex(
            name: "IX_AspNetRoleClaims_RoleId",
            table: "AspNetRoleClaims",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserClaims_UserId",
            table: "AspNetUserClaims",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserLogins_UserId",
            table: "AspNetUserLogins",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserRoles_RoleId",
            table: "AspNetUserRoles",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "IX_Entries_Date",
            table: "Entries",
            column: "Date",
            descending: new bool[0]);

        migrationBuilder.CreateIndex(
            name: "IX_Entries_Headline",
            table: "Entries",
            column: "Headline");

        migrationBuilder.CreateIndex(
            name: "IX_Entries_KindId",
            table: "Entries",
            column: "KindId");

        migrationBuilder.CreateIndex(
            name: "IX_Entries_ProvinceId",
            table: "Entries",
            column: "ProvinceId");

        migrationBuilder.CreateIndex(
            name: "IX_Entries_UserId",
            table: "Entries",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Kinds_Name",
            table: "Kinds",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Messages_Date",
            table: "Messages",
            column: "Date",
            descending: new bool[0]);

        migrationBuilder.CreateIndex(
            name: "IX_Messages_EntryId",
            table: "Messages",
            column: "EntryId");

        migrationBuilder.CreateIndex(
            name: "IX_Messages_ReceiverId",
            table: "Messages",
            column: "ReceiverId");

        migrationBuilder.CreateIndex(
            name: "IX_Messages_SenderId",
            table: "Messages",
            column: "SenderId");

        migrationBuilder.CreateIndex(
            name: "IX_Provinces_Name",
            table: "Provinces",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "RoleNameIndex",
            table: "Roles",
            column: "NormalizedName",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "EmailIndex",
            table: "Users",
            column: "NormalizedEmail");

        migrationBuilder.CreateIndex(
            name: "UserNameIndex",
            table: "Users",
            column: "NormalizedUserName",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AspNetRoleClaims");

        migrationBuilder.DropTable(
            name: "AspNetUserClaims");

        migrationBuilder.DropTable(
            name: "AspNetUserLogins");

        migrationBuilder.DropTable(
            name: "AspNetUserRoles");

        migrationBuilder.DropTable(
            name: "AspNetUserTokens");

        migrationBuilder.DropTable(
            name: "Messages");

        migrationBuilder.DropTable(
            name: "Roles");

        migrationBuilder.DropTable(
            name: "Entries");

        migrationBuilder.DropTable(
            name: "Kinds");

        migrationBuilder.DropTable(
            name: "Provinces");

        migrationBuilder.DropTable(
            name: "Users");
    }
}
