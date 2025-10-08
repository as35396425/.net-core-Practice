
using WebApplication2._Middleware;
using WebApplication2.Repository;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped(typeof(IRepo<>), typeof(FakeRepo<>));
builder.Services.AddScoped(typeof(IRepo<>), typeof(FakeRepo2<>));
builder.Services.AddScoped(typeof(IRepo<>), typeof(FakeRepoProduct<>));


builder.Services.AddSingleton(typeof(IBaseRepo<>), typeof(RepoEnum<>));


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
