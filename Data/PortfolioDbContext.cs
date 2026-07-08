using DevPortfolio.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace DevPortfolio.Data;

public class PortfolioDbContext(DbContextOptions<PortfolioDbContext> options) : DbContext(options)
{
    public DbSet<Project> Projects => Set<Project>();
}