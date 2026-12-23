var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

// --- Routage conventionnel (questions 1 à 3) ---
// Les routes les plus spécifiques doivent être déclarées avant la route "default".
// month est optionnel (?), year = entier à 4 chiffres, month = entier entre 1 et 12.
app.MapControllerRoute(
    name: "MovieByRelease",
    pattern: "MovieConventionnel/released/{year:int:length(4)}/{month:int:range(1,12)?}",
    defaults: new { controller = "MovieConventionnel", action = "ByRelease" });

// --- Routage par attributs (question 4) ---
// MovieController utilise [Route] / [HttpGet]. MapControllerRoute() enregistre aussi les
// contrôleurs à attributs, donc app.MapControllers() n'est pas nécessaire ici.
// Il le serait dans une application sans route conventionnelle (API par exemple).
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
