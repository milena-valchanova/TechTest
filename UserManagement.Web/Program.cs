using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Westwind.AspNetCore.Markdown;

var builder = WebApplication.CreateBuilder(args);

var dbKey = "UsersManagementDb";
var connectionString = builder.Configuration.GetConnectionString(dbKey)
    ?? throw new InvalidOperationException($"Configure {dbKey} in ConnectionStrings");

// Add services to the container.
builder.Services
    .AddDataAccess()
    .AddSqlServerSupport(connectionString)
    .AddDomainServices()
    .AddMarkdown()
    .AddControllersWithViews();

var app = builder.Build();

app.UseMarkdown();

app.UseHsts();
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

app.MapDefaultControllerRoute();

app.Run();
