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
    public class DetailsModel : PageModel
    {
        private readonly razorPagesMovies.Data.razorPagesMoviesContext _context;

        public DetailsModel(razorPagesMovies.Data.razorPagesMoviesContext context)
        {
            _context = context;
        }

        public Movie Movie { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movie.FirstOrDefaultAsync(m => m.Id == id);

            if (movie is not null)
            {
                Movie = movie;

                return Page();
            }

            return NotFound();
        }
    }
}
