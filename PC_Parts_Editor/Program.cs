using System;
using System.Linq;
using System.Threading;
using System.Collections.Generic;
using static System.Net.Mime.MediaTypeNames;


#if DOCKER
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Http.HttpResults;
#else
using System.Windows.Forms;
#endif

namespace PC_Parts_Editor
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
#if DOCKER
            // --- ЛОГИКА ВЕБ-СЕРВЕРА (DOCKER) ---
            var builder = WebApplication.CreateBuilder(args);
            var app = builder.Build();

            // Авто-создание базы при старте
            using (var db = new AppDbContext()) {
                db.Database.EnsureCreated();
            }

            string nodeName = Environment.GetEnvironmentVariable("NODE_NAME") ?? "Нода 1";

            app.MapGet("/", () => {
                using (var db = new AppDbContext()) {
                    var parts = db.Parts.ToList();
                    var rows = string.Join("", parts.Select(p => 
                        $"<tr><td>{p.Id}</td><td>{p.Brand}</td><td>{p.Name}</td><td>{p.Category}</td></tr>"));

                    return Results.Content($@"
                        <html>
                        <head><link rel='stylesheet' href='https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css'></head>
                        <body class='container mt-4'>
                            <div class='alert alert-info'>Вы находитесь на: <b>{nodeName}</b></div>
                            <h1>PC Parts Editor - Web Edition</h1>
                            <div class='card card-body mb-4'>
                                <form action='/add' method='post' class='row g-3'>
                                    <div class='col-md-3'><input name='brand' class='form-control' placeholder='Бренд' required></div>
                                    <div class='col-md-3'><input name='name' class='form-control' placeholder='Название' required></div>
                                    <div class='col-md-3'>
                                        <select name='cat' class='form-select'><option>Процессор</option><option>Видеокарта</option></select>
                                    </div>
                                    <div class='col-md-3'><button type='submit' class='btn btn-success w-100'>Добавить</button></div>
                                </form>
                            </div>
                            <table class='table'><thead><tr><th>ID</th><th>Бренд</th><th>Название</th><th>Категория</th></tr></thead>
                            <tbody>{rows}</tbody></table>
                        </body></html>", "text/html", System.Text.Encoding.UTF8);
                }
            });

            app.MapPost("/add", async (HttpContext context) => {
                var form = await context.Request.ReadFormAsync();
                string brand = form["brand"];
                string name = form["name"];
                string cat = form["cat"];

                using (var db = new AppDbContext()) {
                    ComputerPart part = cat == "Процессор" ? new CpuPart() : new GpuPart();
                    part.Name = name; part.Brand = brand; part.Category = cat;
                    db.Parts.Add(part);
                    db.SaveChanges();
                }
                context.Response.Redirect("/");
            });

            app.Run("http://*:80");

#else
            // --- ЛОГИКА WINFORMS (PC) ---
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
#endif
        }
    }
}