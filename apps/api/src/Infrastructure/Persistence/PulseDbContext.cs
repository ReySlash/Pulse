using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using api.src.Modules.Auth.Entities;

namespace api.src.Infrastructure.Persistence;

public sealed class PulseDbContext(DbContextOptions<PulseDbContext> options)
    : IdentityDbContext<UserModel>(options);
