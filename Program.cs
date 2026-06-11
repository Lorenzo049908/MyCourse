var builder = WebApplication.CreateBuilder(args);

// 1. REGISTRAZIONE DEI SERVIZI
builder.Services.AddControllersWithViews();
builder.Services.AddAuthorization();

var app = builder.Build();

// 2. CONFIGURAZIONE DELLA PIPELINE DEI MIDDLEWARE
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Sostituisci app.MapControllerRoute con questo per fare un test rapido:
app.MapGet("/", () => "Il server funziona!");

app.Run();
