using System;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.EntityFrameworkCore;
using Server.Data;
using Server.Service;
using Microsoft.AspNetCore.Mvc;


var builder = WebApplication.CreateBuilder(args);

// Tillad CORS så API’en kan bruges fra Blazor-clienten
var AllowSomeStuff = "_AllowSomeStuff";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: AllowSomeStuff, builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyHeader()
               .AllowAnyMethod();
    });
});

// Database og services
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("ContextSQLite")));
builder.Services.AddScoped<DataService>();

builder.Services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(options =>
{
    options.SerializerOptions.ReferenceHandler =
        System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});


var app = builder.Build();

// Seed testdata hvis nødvendigt
using (var scope = app.Services.CreateScope())
{
    var dataService = scope.ServiceProvider.GetRequiredService<DataService>();
    dataService.SeedData();
}

app.UseHttpsRedirection();
app.UseCors(AllowSomeStuff);

// Gør så alle responses returneres som JSON
app.Use(async (context, next) =>
{
    context.Response.ContentType = "application/json; charset=utf-8";
    await next(context);
});

// 🧩 GET alle tråde
app.MapGet("/api/threads", (DataService service) =>
{
    return service.GetAllThreads()
        .OrderByDescending(t => t.Created)
        .Take(50); // Kun 50 nyeste
});

// 🧩 GET en specifik tråd (inkl. kommentarer)
app.MapGet("/api/threads/{id}", (DataService service, int id) =>
{
    var thread = service.GetThreadById(id);
    return thread is not null
        ? Results.Ok(thread)
        : Results.NotFound();
});

// 🧩 POST ny kommentar
app.MapPost("/api/threads/{id}/messages", (DataService service, int id, NewMessageData data) =>
{
    string result = service.AddMessage(id, data.Author, data.Text);
    return Results.Ok(new { message = result });
});

// 🧩 POST ny tråd
app.MapPost("/api/threads", (DataService service, NewThreadData data) =>
{
    string result = service.AddThread(data.Title, data.Url, data.Text, data.Author);
    return Results.Ok(new { message = result });
});

app.MapPost("/api/threads/{id}/vote", (DataService service, int id, [FromBody] bool upvote) =>
{
    string result = service.VoteThread(id, upvote);
    return Results.Ok(new { message = result });
});
// Stem på en kommentar
app.MapPost("/api/messages/{id}/vote", (DataService service, int id, [FromBody] bool upvote) =>
{
    string result = service.VoteMessage(id, upvote);
    return Results.Ok(new { message = result });
});



app.Run();

// Request records
record NewThreadData(string Title, string? Url, string? Text, string Author);
record NewMessageData(string Author, string Text);
