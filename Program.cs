using SmartRecipeSuggestor.Repositories;
using SmartRecipeSuggestor.Services;

var builder = WebApplication.CreateBuilder(args);

// Add Services
builder.Services.AddControllers();

// Repositories
builder.Services.AddScoped<CategoryRepository>();
builder.Services.AddScoped<IngredientRepository>();
builder.Services.AddScoped<RecipeRepository>();
builder.Services.AddScoped<RecipeIngredientRepository>();


// Services
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<IngredientService>();
builder.Services.AddScoped<RecipeService>();
builder.Services.AddScoped<RecipeIngredientService>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();