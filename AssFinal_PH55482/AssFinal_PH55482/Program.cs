
using AssFinal_PH55482.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
namespace AssFinal_PH55482
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthorization();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
            });
            var key = "this_is_your_secret_key_123";
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = false,
                 ValidateAudience = false,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
             };
        });

            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("AdminOnly", policy =>
                    policy.RequireRole("Admin")); // chỉ Admin mới được truy cập
            });
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseDefaultFiles();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();


            //app.MapPost("/users/login", async (User user, AppDbContext db) =>
            //{
            //    var users = await db.Users.FirstOrDefaultAsync(u => u.Email == user.Email && u.PasswordHash == user.PasswordHash);

            //    if (user == null)
            //        return Results.BadRequest("Sai thông tin ??ng nh?p");

            //    return Results.Ok(user);
            //});
            app.MapPost("/users/login", async (User loginUser, AppDbContext db) =>
            {
                // Kiểm tra thông tin đăng nhập
                var user = await db.Users
                    .FirstOrDefaultAsync(u => u.Email == loginUser.Email && u.PasswordHash == loginUser.PasswordHash);

                if (user == null)
                    return Results.BadRequest("Sai thông tin đăng nhập");
                // Lấy tên role từ bảng Roles
                var role = await db.Roles.FindAsync(user.RoleId);
                var roleName = role?.RoleName ?? "User"; // nếu không có thì mặc định là User
                // Tạo claims
                var claims = new[]
                {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                 new Claim(ClaimTypes.Name, user.FullName ?? ""),
                new Claim(ClaimTypes.Role, user.RoleId.ToString())
                };

                // Tạo key và credentials
                var keyBytes = Encoding.UTF8.GetBytes("this_is_your_secret_key_123"); // Hoặc lấy từ config
                var key = new SymmetricSecurityKey(keyBytes);
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                // Tạo token
                var token = new JwtSecurityToken(
                    issuer: null, // bạn có thể set nếu muốn
                    audience: null, // bạn có thể set nếu muốn
                    claims: claims,
                    expires: DateTime.Now.AddHours(1),
                    signingCredentials: creds);

                var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

                return Results.Ok(new { token = tokenString });
            });


            #region USERS
            app.MapGet("/api/users", async (AppDbContext db) => await db.Users.ToListAsync()).RequireAuthorization(); ;

            app.MapGet("/api/users/{id}", async (int id, AppDbContext db) =>
                await db.Users.FindAsync(id) is User u ? Results.Ok(u) : Results.NotFound()).RequireAuthorization();

            app.MapPost("/api/users", async (User user, AppDbContext db) =>
            {
                db.Users.Add(user);
                await db.SaveChangesAsync();
                return Results.Created($"/api/users/{user.UserId}", user);
            })
                .RequireAuthorization("AdminOnly");

            app.MapPut("/api/users/{id}", [Authorize(Roles = "Admin")] async (int id, User input, AppDbContext db) =>
            {
                var user = await db.Users.FindAsync(id);
                if (user is null) return Results.NotFound();
                user.FullName = input.FullName;
                user.PasswordHash = input.PasswordHash;
                user.Phone = input.Phone;
                user.Address = input.Address;
                user.Email = input.Email;
                user.RoleId = input.RoleId;
                await db.SaveChangesAsync();
                return Results.NoContent();
            });

            app.MapDelete("/api/users/{id}", async (int id, AppDbContext db) =>
            {
                var user = await db.Users.FindAsync(id);
                if (user is null) return Results.NotFound();
                db.Users.Remove(user);
                await db.SaveChangesAsync();
                return Results.Ok();
            }).RequireAuthorization("AdminOnly");
            #endregion

            #region ROLES
            app.MapCrud<Role>("roles");
            #endregion

            #region CATEGORIES
            app.MapCrud<Category>("categories");
            #endregion

            #region PRODUCTS
            app.MapCrud<Product>("products");
            #endregion
            app.MapGet("/api/products/search", async (string? keyword, int? categoryId, AppDbContext db) =>
            {
                var query = db.Products.AsQueryable();

                if (!string.IsNullOrEmpty(keyword))
                    query = query.Where(p => p.ProductName.Contains(keyword));

                if (categoryId.HasValue)
                    query = query.Where(p => p.CategoryId == categoryId.Value);

                var result = await query.ToListAsync();
                return Results.Ok(result);
            });
            app.MapPost("/api/upload", async (HttpRequest request, IWebHostEnvironment env) =>
            {
                var form = await request.ReadFormAsync();
                var file = form.Files["file"];

                if (file == null || file.Length == 0)
                    return Results.BadRequest("Không có file được chọn");

                var uploadsFolder = Path.Combine(env.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var imageUrl = $"/uploads/{fileName}";
                return Results.Ok(new { imageUrl });
            });


            #region ORDERS
            app.MapCrud<Order>("orders");
            #endregion

            #region ORDERDETAILS
            app.MapCrud<OrderDetail>("orderdetails");
            #endregion

            #region PAYMENTS
            app.MapCrud<Payment>("payments");
            #endregion
            #region CARTITEMS
            app.MapCrud<CartItem>("cartitem");
            #endregion

            



            // Run
            app.MapFallbackToFile("index.html");
            app.Run();
        }

            }
        }


