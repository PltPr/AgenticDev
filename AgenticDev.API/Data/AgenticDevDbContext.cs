using System;
using AgenticDevTeam.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AgenticDev.API.Data;

public class AgenticDevDbContext :DbContext
{
    public AgenticDevDbContext(DbContextOptions<AgenticDevDbContext> options) : base(options)
    {
    }

    public DbSet<AiTask> AiTasks { get; set; } = null!;

}
