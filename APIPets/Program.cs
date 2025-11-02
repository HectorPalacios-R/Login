using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using APIPets.Data;
using APIPets.Models;

namespace APIPets
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Services
            builder.Services.AddAuthorization();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            var app = builder.Build();

            // Pipeline
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();

            // Seed pets and a user (one time)
            app.MapPost("/seedpets", async (ApplicationDbContext db) =>
            {
                if (await db.User.AnyAsync() || await db.Pet.AnyAsync())
                {
                    return Results.BadRequest("The database is already seeded.");
                }

                var passwordHasher = new PasswordHasher<User>();
                var user = new User
                {
                    Username = "petowner",
                    Email = "owner@example.com",
                    Role = "User"
                };
                user.PasswordHash = passwordHasher.HashPassword(user, "Password123!");

                var pets = new List<Pets>
                {
                    new Pets { Name = "Buddy", Breed = "Golden Retriever" },
                    new Pets { Name = "Lucky", Breed = "Siamese Cat" },
                    new Pets { Name = "Rocky", Breed = "Boxer", ImageUrl = "https://picsum.photos/200/301" }
                };

                db.User.Add(user);
                db.Pet.AddRange(pets);
                await db.SaveChangesAsync();

                return Results.Ok("Database seeded successfully with 1 user and 3 pets.");
            })
            .WithOpenApi();

            // Register
            app.MapPost("/register", async (UserRegisterDto newUser, ApplicationDbContext db) =>
            {
                if (await db.User.AnyAsync(u => u.Username == newUser.Username || u.Email == newUser.Email))
                {
                    return Results.BadRequest("Username or email already exists.");
                }

                var passwordHasher = new PasswordHasher<User>();
                var user = new User
                {
                    Username = newUser.Username,
                    Email = newUser.Email,
                    Role = newUser.Role
                };
                user.PasswordHash = passwordHasher.HashPassword(user, newUser.Password);

                db.User.Add(user);
                await db.SaveChangesAsync();

                return Results.Created($"/users/{user.Username}", new
                {
                    user.Username,
                    user.Email,
                    user.Role
                });
            })
            .WithOpenApi();

            // Login
            app.MapPost("/login", async (UserLoginDto loginUser, ApplicationDbContext db) =>
            {
                var user = await db.User.FirstOrDefaultAsync(u => u.Username == loginUser.Username);
                if (user == null)
                {
                    return Results.BadRequest("Invalid username or password.");
                }

                var passwordHasher = new PasswordHasher<User>();
                var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, loginUser.Password);
                if (result == PasswordVerificationResult.Failed)
                {
                    return Results.BadRequest("Invalid username or password.");
                }

                return Results.Ok(new { Message = "Login successful!", user.Username, user.Email, user.Role });
            })
            .WithOpenApi();

            // Pets CRUD
            app.MapGet("/pets", async (ApplicationDbContext db) =>
                await db.Pet.ToListAsync())
            .WithOpenApi();

            app.MapGet("/pets/{id:int}", async (int id, ApplicationDbContext db) =>
            {
                var pet = await db.Pet.FindAsync(id);
                return pet is null ? Results.NotFound() : Results.Ok(pet);
            })
            .WithOpenApi();

            app.MapPost("/pets", async (PetCreateDto newPet, ApplicationDbContext db) =>
            {
                var pet = new Pets
                {
                    Name = newPet.Name,
                    Breed = newPet.Breed,
                    ImageUrl = newPet.ImageUrl
                };

                db.Pet.Add(pet);
                await db.SaveChangesAsync();

                return Results.Created($"/pets/{pet.Id}", pet);
            })
            .WithOpenApi();

            app.MapPut("/pets/{id:int}", async (int id, PetUpdateDto updatedPet, ApplicationDbContext db) =>
            {
                var pet = await db.Pet.FindAsync(id);
                if (pet is null) return Results.NotFound();

                pet.Name = updatedPet.Name;
                pet.Breed = updatedPet.Breed;
                pet.ImageUrl = updatedPet.ImageUrl;

                await db.SaveChangesAsync();
                return Results.NoContent();
            })
            .WithOpenApi();

            app.MapDelete("/pets/{id:int}", async (int id, ApplicationDbContext db) =>
            {
                var pet = await db.Pet.FindAsync(id);
                if (pet is null) return Results.NotFound();

                db.Pet.Remove(pet);
                await db.SaveChangesAsync();
                return Results.NoContent();
            })
            .WithOpenApi();

            app.Run();
        }
    }

    public record UserRegisterDto(string Username, string Email, string Password, string Role);
    public record UserLoginDto(string Username, string Password);
    public record PetCreateDto(string Name, string Breed, string ImageUrl);
    public record PetUpdateDto(string Name, string Breed, string ImageUrl);
}
