using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Mission_7.Data;
using Mission_7.Models;

// This controller handles all four CRUD operations for the movie collection:
// Create (Add), Read (Index), Update (Edit), Delete (Delete).
namespace Mission_7.Controllers;

/// <summary>
/// Handles all movie CRUD requests.
/// Uses MovieDbContext to read and write data in the SQLite database.
/// </summary>
public class MoviesController : Controller
{
    // We store the database context in a private field so every action can use it.
    // "readonly" means it can only be set in the constructor.
    private readonly MovieDbContext _context;

    // Dependency injection: ASP.NET Core automatically provides a MovieDbContext when this controller is created.
    public MoviesController(MovieDbContext context)
    {
        _context = context;
    }

    // -------------------------------------------------------------------------
    // READ: Display the full movie list
    // -------------------------------------------------------------------------

    // Index action: runs when the user goes to /Movies or clicks "View Collection".
    public IActionResult Index()
    {
        // .Include(m => m.Category) tells EF Core to also load each movie's Category row (a JOIN).
        // .OrderBy(m => m.Title) sorts the results alphabetically.
        // .ToList() executes the SQL query and returns a List<Movie>.
        var movies = _context.Movies
            .Include(m => m.Category)
            .OrderBy(m => m.Title)
            .ToList();

        return View(movies);
    }

    // -------------------------------------------------------------------------
    // CREATE: Show the "Add Movie" form and save a new movie
    // -------------------------------------------------------------------------

    // [HttpGet] runs when the user navigates to /Movies/Add.
    // We pass an empty Movie so the form fields start blank.
    [HttpGet]
    public IActionResult Add()
    {
        LoadCategories();
        return View(new Movie());
    }

    // [HttpPost] runs when the user submits the Add form.
    // ASP.NET Core binds the submitted form fields to the "movie" parameter automatically (model binding).
    [HttpPost]
    [ValidateAntiForgeryToken]  // Prevents cross-site request forgery (CSRF) attacks.
    public IActionResult Add(Movie movie)
    {
        // ModelState.IsValid is false if any [Required] or [Range] rules were broken.
        if (ModelState.IsValid)
        {
            // Add the new movie to the in-memory change tracker, then write it to the database.
            _context.Movies.Add(movie);
            _context.SaveChanges();

            // TempData passes a one-time success message to the next page (Index).
            TempData["SuccessMessage"] = $"\"{movie.Title}\" has been added to the collection.";
            return RedirectToAction(nameof(Index));
        }

        // Validation failed — reload categories and re-show the form with error messages.
        LoadCategories();
        return View(movie);
    }

    // -------------------------------------------------------------------------
    // UPDATE: Show the "Edit Movie" form and save changes
    // -------------------------------------------------------------------------

    // [HttpGet] runs when the user clicks "Edit" on a movie row.
    // The "id" parameter comes from the URL: /Movies/Edit/5
    [HttpGet]
    public IActionResult Edit(int id)
    {
        // Find the movie by its primary key. Returns null if not found.
        var movie = _context.Movies.Find(id);

        if (movie == null)
            return NotFound();

        LoadCategories();
        return View(movie);
    }

    // [HttpPost] runs when the user submits the Edit form.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(Movie movie)
    {
        if (ModelState.IsValid)
        {
            // Update() marks all properties of the movie as modified.
            // SaveChanges() writes the UPDATE statement to the database.
            _context.Movies.Update(movie);
            _context.SaveChanges();

            TempData["SuccessMessage"] = $"\"{movie.Title}\" has been updated.";
            return RedirectToAction(nameof(Index));
        }

        LoadCategories();
        return View(movie);
    }

    // -------------------------------------------------------------------------
    // DELETE: Show a confirmation page and remove the movie
    // -------------------------------------------------------------------------

    // [HttpGet] runs when the user clicks "Delete" on a movie row.
    // We load the full movie (with Category) so the confirmation page can display details.
    [HttpGet]
    public IActionResult Delete(int id)
    {
        var movie = _context.Movies
            .Include(m => m.Category)
            .FirstOrDefault(m => m.MovieId == id);

        if (movie == null)
            return NotFound();

        return View(movie);
    }

    // [HttpPost, ActionName("Delete")] runs when the user confirms deletion.
    // ActionName("Delete") lets ASP.NET Core route this POST to /Movies/Delete even though the method is named DeleteConfirmed.
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var movie = _context.Movies.Find(id);

        if (movie != null)
        {
            // Remove() marks the movie for deletion; SaveChanges() executes the DELETE statement.
            _context.Movies.Remove(movie);
            _context.SaveChanges();

            TempData["SuccessMessage"] = $"\"{movie.Title}\" has been removed from the collection.";
        }

        return RedirectToAction(nameof(Index));
    }

    // -------------------------------------------------------------------------
    // Helper
    // -------------------------------------------------------------------------

    // Loads the categories into ViewBag so Add and Edit views can display a dropdown.
    // SelectList wraps the data in a format that <select asp-items> understands.
    private void LoadCategories()
    {
        ViewBag.Categories = new SelectList(
            _context.Categories.OrderBy(c => c.CategoryName),
            "CategoryId",    // value sent to the server
            "CategoryName"   // text shown in the dropdown
        );
    }
}
