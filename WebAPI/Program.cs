using Autofac;
using Autofac.Extensions.DependencyInjection;
using Business.Abstract;
using Business.Concrete;
using Business.DependencyResolvers.Autofac;
using Core.Utilities.IoC;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework;
using DataAccess.Concrete.InMemory;
using WebAPI.Extensions;
using Core.Extensions;
using Core.DependencyResolvers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Autofac, Ninject, CastleWindsor, StructureMap, LightInject, DryInject --> .NET'te builtin Ioc Container otomatik yapýyordu.
// PostSharp (Ücretli versiyonu olan, kurumsallarda kullanýlabilen, Çek Cumhuriyetli bir firma tarafýndan yapýlmýþ)
// AddSingleton : Tüm client lar için bellekte tek bir instance oluþturuyoruz. Ýçerisinde data tutmuyorsak kullanýyoru.
// Ama mesela alýþveriþ sitesinde kullanýrsak (sepeti Manager'da tutuyorsak) herkesin sepeti birbirine girer.
// Ama db'de tutuyorsak problem olmayabilir.

//builder.Services.AddSingleton<IProductService, ProductManager>();
//builder.Services.AddSingleton<IProductDal, EfProductDal>();

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory()).ConfigureContainer<ContainerBuilder>(containerBuilder =>
{
    containerBuilder.RegisterModule(new AutofacBusinessModule());
});

builder.Services.AddControllers();  // Controller servisleri

builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

// SecuredOperation içinde HttpContext'e ulaþmak için gerekli
builder.Services.AddHttpContextAccessor();

//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowOrigin", policy =>
//    {
//        policy
//            .WithOrigins("http://localhost:4200", "http://localhost:3000")
//            .AllowAnyHeader()
//            .AllowAnyMethod();
//    });
//});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddAuthorization();

// SecuredOperation gibi aspect'lerin ServiceTool üzerinden servis alabilmesi için gerekli
// ServiceTool.Create(builder.Services);

builder.Services.AddDependencyResolvers(new ICoreModule[]
{
    new CoreModule()
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
//app.UseCors("AllowOrigin");


// JWT middleware sýrasý önemli
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
