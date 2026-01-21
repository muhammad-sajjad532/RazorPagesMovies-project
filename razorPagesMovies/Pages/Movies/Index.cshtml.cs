using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using razorPagesMovies.Data;
using razorPagesMovies.Models;

namespace razorPagesMovies.Pages.Movies
{
    public class IndexModel : PageModel
    {
        private readonly razorPagesMovies.Data.razorPagesMoviesContext _context;

        public IndexModel(razorPagesMovies.Data.razorPagesMoviesContext context)
        {
            _context = context;
        }

        public IList<Movie> Movie { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Movie = await _context.Movie.ToListAsync();
        }
    }
}
