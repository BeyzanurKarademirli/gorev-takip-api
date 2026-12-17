using GorevTakipApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GorevTakipApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
}
