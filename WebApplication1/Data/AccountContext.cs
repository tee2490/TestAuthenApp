using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class AccountContext(DbContextOptions<AccountContext> options) : IdentityDbContext<WebApplication1.Data.ApplicationUser>(options)
{
}
