using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using razorPagesMovies.Models;

namespace razorPagesMovies.Data
{
    public class razorPagesMoviesContext : DbContext
    {
        public razorPagesMoviesContext (DbContextOptions<razorPagesMoviesContext> options)
            : base(options)
        {
        }

        public DbSet<razorPagesMovies.Models.Movie> Movie { get; set; } = default!;
    }
}
