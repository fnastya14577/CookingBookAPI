using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using RecipeApi.Data;

namespace RecipeApi.Migrations;

/// <summary>
/// Начальная миграция, создающая таблицы, связи и тестовые данные кулинарной книги.
/// </summary>
[DbContext(typeof(AppDbContext))]
[Migration("20261219000000_InitialCreate")]
public class InitialCreate : Migration
{
    /// <summary>
    /// Создаёт таблицы, индексы, связи и добавляет начальные записи.
    /// </summary>
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Categories",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_Categories", x => x.Id));

        migrationBuilder.CreateTable(
            name: "Recipes",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CategoryId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Recipes", x => x.Id);
                table.ForeignKey("FK_Recipes_Categories_CategoryId", x => x.CategoryId,
                    "Categories", "Id", onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Ingredients",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                RecipeId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Ingredients", x => x.Id);
                table.ForeignKey("FK_Ingredients_Recipes_RecipeId", x => x.RecipeId,
                    "Recipes", "Id", onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex("IX_Recipes_CategoryId", "Recipes", "CategoryId");
        migrationBuilder.CreateIndex("IX_Ingredients_RecipeId", "Ingredients", "RecipeId");

        migrationBuilder.InsertData("Categories", new[] { "Id", "Name" }, new object[,]
        {
            { 1, "Супы" }, { 2, "Салаты" }, { 3, "Завтраки" },
            { 4, "Десерты" }, { 5, "Гарниры" }
        });
        migrationBuilder.InsertData("Recipes", new[] { "Id", "Name", "CategoryId" }, new object[,]
        {
            { 1, "Тыквенный суп", 1 }, { 2, "Овощной салат", 2 }, { 3, "Овсяная каша", 3 },
            { 4, "Яблочный пирог", 4 }, { 5, "Рис отварной", 5 }
        });
        migrationBuilder.InsertData("Ingredients", new[] { "Id", "Name", "RecipeId" }, new object[,]
        {
            { 1, "Тыква", 1 }, { 2, "Огурец", 2 }, { 3, "Овсяные хлопья", 3 },
            { 4, "Яблоко", 4 }, { 5, "Рис", 5 }
        });
    }

    /// <summary>
    /// Откатывает миграцию, удаляя таблицы в обратном порядке.
    /// </summary>
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("Ingredients");
        migrationBuilder.DropTable("Recipes");
        migrationBuilder.DropTable("Categories");
    }

    /// <summary>
    /// Описывает модель базы после применения начальной миграции.
    /// </summary>
    protected override void BuildTargetModel(ModelBuilder modelBuilder) =>
        InitialSqlServerModel.Build(modelBuilder);
}

// Фиксированный снимок структуры начальной миграции, а не текущих моделей.
/// <summary>
/// Хранит фиксированное описание начальной модели SQL Server.
/// </summary>
internal static class InitialSqlServerModel
{
    /// <summary>
    /// Настраивает структуру начальной модели, связи и данные.
    /// </summary>
    public static void Build(ModelBuilder b)
    {
        b.HasAnnotation("ProductVersion", "8.0.22")
            .HasAnnotation("Relational:MaxIdentifierLength", 128);
        SqlServerModelBuilderExtensions.UseIdentityColumns(b);

        string[] tables = ["Categories", "Recipes", "Ingredients"];
        string[] types = ["Category", "Recipe", "Ingredient"];
        string[][] names =
        [
            ["Супы", "Салаты", "Завтраки", "Десерты", "Гарниры"],
            ["Тыквенный суп", "Овощной салат", "Овсяная каша", "Яблочный пирог", "Рис отварной"],
            ["Тыква", "Огурец", "Овсяные хлопья", "Яблоко", "Рис"]
        ];

        for (int j = 0; j < types.Length; j++)
        {
            var entity = b.Entity("RecipeApi.Models." + types[j]);
            var id = entity.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(id);
            entity.Property<string>("Name").IsRequired().HasColumnType("nvarchar(max)");
            entity.HasKey("Id");
            entity.ToTable(tables[j]);
            string fk = j == 1 ? "CategoryId" : "RecipeId";
            if (j > 0)
            {
                entity.Property<int>(fk).HasColumnType("int");
                entity.HasIndex(fk);
            }
            for (int i = 0; i < 5; i++)
            {
                if (j == 0) entity.HasData(new { Id = i + 1, Name = names[j][i] });
                if (j == 1) entity.HasData(new { Id = i + 1, Name = names[j][i], CategoryId = i + 1 });
                if (j == 2) entity.HasData(new { Id = i + 1, Name = names[j][i], RecipeId = i + 1 });
            }
        }

        b.Entity("RecipeApi.Models.Recipe")
            .HasOne("RecipeApi.Models.Category", "Category")
            .WithMany().HasForeignKey("CategoryId").OnDelete(DeleteBehavior.Cascade).IsRequired();
        b.Entity("RecipeApi.Models.Ingredient")
            .HasOne("RecipeApi.Models.Recipe", "Recipe")
            .WithMany().HasForeignKey("RecipeId").OnDelete(DeleteBehavior.Cascade).IsRequired();

        b.Entity("RecipeApi.Models.Recipe").Navigation("Category");
        b.Entity("RecipeApi.Models.Ingredient").Navigation("Recipe");
    }
}