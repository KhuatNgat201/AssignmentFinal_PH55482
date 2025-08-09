using Microsoft.EntityFrameworkCore;

namespace AssFinal_PH55482.Models
{
    public static class MapCrudExtensions
    {
        public static void MapCrud<T>(this WebApplication app, string routePrefix) where T : class
        {
            app.MapGet($"/api/{routePrefix}", async (AppDbContext db) =>
                await db.Set<T>().ToListAsync());

            app.MapGet($"/api/{routePrefix}/{{id}}", async (int id, AppDbContext db) =>
                await db.Set<T>().FindAsync(id) is T entity ? Results.Ok(entity) : Results.NotFound());

            app.MapPost($"/api/{routePrefix}", async (T entity, AppDbContext db) =>
            {
                db.Set<T>().Add(entity);
                await db.SaveChangesAsync();
                return Results.Created($"/api/{routePrefix}", entity);
            });

            app.MapPut($"/api/{routePrefix}/{{id}}", async (int id, T input, AppDbContext db) =>
            {
                var entity = await db.Set<T>().FindAsync(id);
                if (entity == null) return Results.NotFound();
                db.Entry(entity).CurrentValues.SetValues(input);
                await db.SaveChangesAsync();
                return Results.NoContent();
            });

            app.MapDelete($"/api/{routePrefix}/{{id}}", async (int id, AppDbContext db) =>
            {
                var entity = await db.Set<T>().FindAsync(id);
                if (entity == null) return Results.NotFound();
                db.Set<T>().Remove(entity);
                await db.SaveChangesAsync();
                return Results.Ok();
            });
        }
    }
}
