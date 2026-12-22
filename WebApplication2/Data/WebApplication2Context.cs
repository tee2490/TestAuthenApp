using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class WebApplication2Context(DbContextOptions<WebApplication2Context> options) : IdentityDbContext<WebApplication2.Data.ApplicationUser>(options)
{
}
