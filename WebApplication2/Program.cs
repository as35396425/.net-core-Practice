
using WebApplication2.Repository;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Models;
var builder = WebApplication.CreateBuilder(args);

var connectString = builder.Configuration.GetConnectionString("DefaultConnection");



// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped(typeof(IRepo<>), typeof(FakeRepo<>));
builder.Services.AddScoped(typeof(IRepo<>), typeof(FakeRepo2<>));
<<<<<<< HEAD
builder.Services.AddScoped(typeof(IRepo<Product>), typeof(Repo<Product>));

//解法一：抽出非泛型的基底介面
builder.Services.AddScoped<IRepoGeneral, FakeRepoGeneral<Students>>();
builder.Services.AddScoped<IRepoGeneral,FakeRepoG2<Product>>();
//builder.Services.AddScoped(typeof(IRepoGeneral), typeof(RepoG<>));
=======
builder.Services.AddScoped(typeof(IRepo<>), typeof(FakeRepoProduct<>));
builder.Services.AddScoped(typeof(IBaseRepo<>), typeof(RepoEnum<>));
>>>>>>> c5822f47e1afc641c9aa754f6f731de6ef83e19c


builder.Services.AddDbContext<ProductContext>(option =>
    option.UseSqlite(connectString)
    );
builder.Services.AddTransient<ProductContext>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.Use((context, next) => next());

app.Use(async (context, next) =>
{
    
    //context.Response.WriteAsync("use2req.\n");
    await next();
    
    //context.Response.WriteAsync("use2res.\n");
});


app.Use(async (context, next) =>
{

    //context.Response.WriteAsync($"Environment: {app.Environment.EnvironmentName}\n");

    await next();

});






app.MapControllers();


app.Map("/map/x", MapFunction);
app.MapGet("/map", async context =>
{
    await context.Response.WriteAsync("Map get.\n");
});

static async void MapFunction(HttpContext a)
{
    
    await a.Response.WriteAsync("through Map Func.\n");

}

//app.Run(async context =>
//{
//    await context.Response.WriteAsync("Hello from 2nd delegate.\n");
//});


app.Run();

