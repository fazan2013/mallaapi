using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Malla_api.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Slug = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    NameSi = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    NameTa = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Districts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    Province = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Districts", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Phone = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: false),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    IsVerified = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsShop = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "SubCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    Slug = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubCategories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SubCategories_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Cities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    DistrictId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cities_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Ads",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    SubCategoryId = table.Column<int>(type: "int", nullable: false),
                    CityId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "varchar(5000)", maxLength: 5000, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    PriceUnit = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true),
                    Negotiable = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Condition = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true),
                    Status = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    IsFeatured = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsUrgent = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Specs = table.Column<string>(type: "json", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ads", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ads_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Ads_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Ads_SubCategories_SubCategoryId",
                        column: x => x.SubCategoryId,
                        principalTable: "SubCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Ads_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AdImages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    AdId = table.Column<int>(type: "int", nullable: false),
                    Url = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdImages_Ads_AdId",
                        column: x => x.AdId,
                        principalTable: "Ads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name", "NameSi", "NameTa", "Slug", "SortOrder" },
                values: new object[,]
                {
                    { 1, "Vehicles", "වාහන", null, "vehicles", 0 },
                    { 2, "Property", "දේපළ", null, "property", 1 },
                    { 3, "Mobile Phones", "ජංගම දුරකථන", null, "mobiles", 2 },
                    { 4, "Electronics", "ඉලෙක්ට්‍රොනික", null, "electronics", 3 },
                    { 5, "Home & Garden", "නිවස සහ වත්ත", null, "home-garden", 4 },
                    { 6, "Jobs", "රැකියා", null, "jobs", 5 },
                    { 7, "Services", "සේවා", null, "services", 6 },
                    { 8, "Fashion", "විලාසිතා", null, "fashion", 7 },
                    { 9, "Animals", "සතුන්", null, "animals", 8 },
                    { 10, "Hobby & Sport", "විනෝදාංශ", null, "hobby-sport", 9 },
                    { 11, "Business & Industry", "ව්‍යාපාර", null, "business", 10 },
                    { 12, "Education", "අධ්‍යාපනය", null, "education", 11 },
                    { 13, "Agriculture", "කෘෂිකර්මය", null, "agriculture", 12 },
                    { 14, "Food", "ආහාර", null, "food", 13 }
                });

            migrationBuilder.InsertData(
                table: "Districts",
                columns: new[] { "Id", "Name", "Province" },
                values: new object[,]
                {
                    { 1, "Colombo", "Western" },
                    { 2, "Gampaha", "Western" },
                    { 3, "Kalutara", "Western" },
                    { 4, "Kandy", "Central" },
                    { 5, "Matale", "Central" },
                    { 6, "Nuwara Eliya", "Central" },
                    { 7, "Galle", "Southern" },
                    { 8, "Matara", "Southern" },
                    { 9, "Hambantota", "Southern" },
                    { 10, "Jaffna", "Northern" },
                    { 11, "Kilinochchi", "Northern" },
                    { 12, "Mannar", "Northern" },
                    { 13, "Vavuniya", "Northern" },
                    { 14, "Mullaitivu", "Northern" },
                    { 15, "Batticaloa", "Eastern" },
                    { 16, "Ampara", "Eastern" },
                    { 17, "Trincomalee", "Eastern" },
                    { 18, "Kurunegala", "North Western" },
                    { 19, "Puttalam", "North Western" },
                    { 20, "Anuradhapura", "North Central" },
                    { 21, "Polonnaruwa", "North Central" },
                    { 22, "Badulla", "Uva" },
                    { 23, "Monaragala", "Uva" },
                    { 24, "Ratnapura", "Sabaragamuwa" },
                    { 25, "Kegalle", "Sabaragamuwa" }
                });

            migrationBuilder.InsertData(
                table: "Cities",
                columns: new[] { "Id", "DistrictId", "Name" },
                values: new object[,]
                {
                    { 1, 1, "Colombo 1-15" },
                    { 2, 1, "Dehiwala" },
                    { 3, 1, "Mount Lavinia" },
                    { 4, 1, "Nugegoda" },
                    { 5, 1, "Maharagama" },
                    { 6, 1, "Kottawa" },
                    { 7, 1, "Battaramulla" },
                    { 8, 1, "Rajagiriya" },
                    { 9, 1, "Homagama" },
                    { 10, 1, "Kaduwela" },
                    { 11, 2, "Negombo" },
                    { 12, 2, "Gampaha" },
                    { 13, 2, "Kadawatha" },
                    { 14, 2, "Kelaniya" },
                    { 15, 2, "Ja-Ela" },
                    { 16, 2, "Wattala" },
                    { 17, 2, "Kiribathgoda" },
                    { 18, 3, "Panadura" },
                    { 19, 3, "Kalutara" },
                    { 20, 3, "Horana" },
                    { 21, 3, "Beruwala" },
                    { 22, 3, "Matugama" },
                    { 23, 4, "Kandy" },
                    { 24, 4, "Peradeniya" },
                    { 25, 4, "Katugastota" },
                    { 26, 4, "Gampola" },
                    { 27, 4, "Kundasale" },
                    { 28, 5, "Matale" },
                    { 29, 5, "Dambulla" },
                    { 30, 5, "Galewela" },
                    { 31, 6, "Nuwara Eliya" },
                    { 32, 6, "Hatton" },
                    { 33, 6, "Talawakele" },
                    { 34, 7, "Galle" },
                    { 35, 7, "Hikkaduwa" },
                    { 36, 7, "Ambalangoda" },
                    { 37, 7, "Karapitiya" },
                    { 38, 8, "Matara" },
                    { 39, 8, "Weligama" },
                    { 40, 8, "Akuressa" },
                    { 41, 9, "Hambantota" },
                    { 42, 9, "Tangalle" },
                    { 43, 9, "Tissamaharama" },
                    { 44, 10, "Jaffna" },
                    { 45, 10, "Chavakachcheri" },
                    { 46, 10, "Point Pedro" },
                    { 47, 11, "Kilinochchi" },
                    { 48, 12, "Mannar" },
                    { 49, 13, "Vavuniya" },
                    { 50, 14, "Mullaitivu" },
                    { 51, 15, "Batticaloa" },
                    { 52, 15, "Kattankudy" },
                    { 53, 16, "Ampara" },
                    { 54, 16, "Kalmunai" },
                    { 55, 17, "Trincomalee" },
                    { 56, 17, "Kinniya" },
                    { 57, 18, "Kurunegala" },
                    { 58, 18, "Kuliyapitiya" },
                    { 59, 18, "Narammala" },
                    { 60, 19, "Puttalam" },
                    { 61, 19, "Chilaw" },
                    { 62, 19, "Wennappuwa" },
                    { 63, 20, "Anuradhapura" },
                    { 64, 20, "Kekirawa" },
                    { 65, 21, "Polonnaruwa" },
                    { 66, 21, "Kaduruwela" },
                    { 67, 22, "Badulla" },
                    { 68, 22, "Bandarawela" },
                    { 69, 22, "Ella" },
                    { 70, 23, "Monaragala" },
                    { 71, 23, "Wellawaya" },
                    { 72, 24, "Ratnapura" },
                    { 73, 24, "Embilipitiya" },
                    { 74, 24, "Balangoda" },
                    { 75, 25, "Kegalle" },
                    { 76, 25, "Mawanella" },
                    { 77, 25, "Warakapola" }
                });

            migrationBuilder.InsertData(
                table: "SubCategories",
                columns: new[] { "Id", "CategoryId", "Name", "Slug", "SortOrder" },
                values: new object[,]
                {
                    { 1, 1, "Cars", "cars", 0 },
                    { 2, 1, "Motorbikes", "motorbikes", 1 },
                    { 3, 1, "Three Wheelers", "three-wheelers", 2 },
                    { 4, 1, "Vans", "vans", 3 },
                    { 5, 1, "Lorries", "lorries", 4 },
                    { 6, 1, "Auto Parts", "auto-parts", 5 },
                    { 7, 2, "Land", "land", 0 },
                    { 8, 2, "Houses", "houses", 1 },
                    { 9, 2, "Apartments", "apartments", 2 },
                    { 10, 2, "Commercial", "commercial", 3 },
                    { 11, 2, "Rooms & Annexes", "rooms-annexes", 4 },
                    { 12, 3, "Phones", "phones", 0 },
                    { 13, 3, "Accessories", "accessories", 1 },
                    { 14, 3, "Tablets", "tablets", 2 },
                    { 15, 3, "Smart Watches", "smart-watches", 3 },
                    { 16, 4, "Laptops", "laptops", 0 },
                    { 17, 4, "TVs", "tvs", 1 },
                    { 18, 4, "Cameras", "cameras", 2 },
                    { 19, 4, "Audio", "audio", 3 },
                    { 20, 4, "Gaming", "gaming", 4 },
                    { 21, 5, "Furniture", "furniture", 0 },
                    { 22, 5, "Appliances", "appliances", 1 },
                    { 23, 5, "Kitchen", "kitchen", 2 },
                    { 24, 5, "Garden", "garden", 3 },
                    { 25, 6, "IT", "it", 0 },
                    { 26, 6, "Sales", "sales", 1 },
                    { 27, 6, "Driving", "driving", 2 },
                    { 28, 6, "Hospitality", "hospitality", 3 },
                    { 29, 6, "Overseas", "overseas", 4 },
                    { 30, 7, "Repairs", "repairs", 0 },
                    { 31, 7, "Events", "events", 1 },
                    { 32, 7, "Tuition", "tuition", 2 },
                    { 33, 7, "Transport", "transport", 3 },
                    { 34, 7, "Health & Beauty", "health-beauty", 4 },
                    { 35, 8, "Clothing", "clothing", 0 },
                    { 36, 8, "Shoes", "shoes", 1 },
                    { 37, 8, "Bags", "bags", 2 },
                    { 38, 8, "Jewellery", "jewellery", 3 },
                    { 39, 8, "Watches", "watches", 4 },
                    { 40, 9, "Dogs", "dogs", 0 },
                    { 41, 9, "Cats", "cats", 1 },
                    { 42, 9, "Birds", "birds", 2 },
                    { 43, 9, "Farm Animals", "farm-animals", 3 },
                    { 44, 9, "Pet Food", "pet-food", 4 },
                    { 45, 10, "Bicycles", "bicycles", 0 },
                    { 46, 10, "Fitness", "fitness", 1 },
                    { 47, 10, "Music", "music", 2 },
                    { 48, 10, "Books", "books", 3 },
                    { 49, 10, "Collectibles", "collectibles", 4 },
                    { 50, 11, "Machinery", "machinery", 0 },
                    { 51, 11, "Office", "office", 1 },
                    { 52, 11, "Raw Materials", "raw-materials", 2 },
                    { 53, 11, "Solar", "solar", 3 },
                    { 54, 12, "Classes", "classes", 0 },
                    { 55, 12, "Textbooks", "textbooks", 1 },
                    { 56, 12, "Courses", "courses", 2 },
                    { 57, 13, "Crops", "crops", 0 },
                    { 58, 13, "Seeds & Plants", "seeds-plants", 1 },
                    { 59, 13, "Tools", "tools", 2 },
                    { 60, 13, "Tea & Spices", "tea-spices", 3 },
                    { 61, 14, "Home Made", "home-made", 0 },
                    { 62, 14, "Catering", "catering", 1 },
                    { 63, 14, "Bakery", "bakery", 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AdImages_AdId",
                table: "AdImages",
                column: "AdId");

            migrationBuilder.CreateIndex(
                name: "IX_Ads_CategoryId",
                table: "Ads",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Ads_CityId",
                table: "Ads",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_Ads_Price",
                table: "Ads",
                column: "Price");

            migrationBuilder.CreateIndex(
                name: "IX_Ads_Status_CreatedAt",
                table: "Ads",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Ads_SubCategoryId",
                table: "Ads",
                column: "SubCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Ads_UserId",
                table: "Ads",
                column: "UserId");

            // Hand-written: the MySQL provider ignores IsFullText(), see AdConfiguration.
            migrationBuilder.Sql("CREATE FULLTEXT INDEX `FT_Ads_Title_Description` ON `Ads` (`Title`, `Description`);");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Slug",
                table: "Categories",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cities_DistrictId_Name",
                table: "Cities",
                columns: new[] { "DistrictId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Districts_Name",
                table: "Districts",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SubCategories_CategoryId_Slug",
                table: "SubCategories",
                columns: new[] { "CategoryId", "Slug" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Phone",
                table: "Users",
                column: "Phone",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdImages");

            migrationBuilder.DropTable(
                name: "Ads");

            migrationBuilder.DropTable(
                name: "Cities");

            migrationBuilder.DropTable(
                name: "SubCategories");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Districts");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
