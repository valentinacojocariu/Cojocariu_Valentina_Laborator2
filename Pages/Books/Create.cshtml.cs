using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Cojocariu_Valentina_Lab2.Data;
using Cojocariu_Valentina_Lab2.Models;

namespace Cojocariu_Valentina_Lab2.Pages.Books
{
    public class CreateModel : BookCategoriesPageModel
    {
        private readonly Cojocariu_Valentina_Lab2.Data.Cojocariu_Valentina_Lab2Context _context;

        public CreateModel(Cojocariu_Valentina_Lab2.Data.Cojocariu_Valentina_Lab2Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            ViewData["PublisherID"] = new SelectList(_context.Set<Publisher>(), "ID", "PublisherName");
            ViewData["AuthorID"] = new SelectList(
                _context.Set<Author>().Select(a => new {
                    a.ID,
                    FullName = a.FirstName + " " + a.LastName
                }),
                "ID",
                "FullName");

            var book = new Book();
            book.BookCategories = new List<BookCategory>();
            PopulateAssignedCategoryData(_context, book);

            return Page();
        }

        [BindProperty]
        public Book Book { get; set; } = default!;

        // Am combinat cele două metode OnPostAsync într-una singură
        public async Task<IActionResult> OnPostAsync(string[] selectedCategories)
        {
            // Verificarea ModelState trebuie făcută prima
            if (!ModelState.IsValid)
            {
                // Dacă modelul nu e valid, trebuie să repopulăm dropdown-urile și checkbox-urile
                ViewData["PublisherID"] = new SelectList(_context.Set<Publisher>(), "ID", "PublisherName", Book.PublisherID);
                ViewData["AuthorID"] = new SelectList(
                    _context.Set<Author>().Select(a => new {
                        a.ID,
                        FullName = a.FirstName + " " + a.LastName
                    }),
                    "ID",
                    "FullName",
                    Book.AuthorID);

                // Re-populăm categoriile. `Book` nu este încă în context,
                // dar `PopulateAssignedCategoryData` va gestiona asta.
                // Trebuie să ne asigurăm că lista nu e nulă.
                if (Book.BookCategories == null)
                {
                    Book.BookCategories = new List<BookCategory>();
                }

                // Actualizăm selecțiile pe baza a ceea ce a bifat utilizatorul, chiar dacă e invalid
                UpdateBookCategories(_context, selectedCategories, Book);
                PopulateAssignedCategoryData(_context, Book);

                return Page();
            }

            // Procesăm categoriile. Nu mai creăm 'newBook'.
            // Folosim proprietatea 'Book' care este deja legată de formular ([BindProperty])
            if (selectedCategories != null)
            {
                Book.BookCategories = new List<BookCategory>();
                foreach (var cat in selectedCategories)
                {
                    var catToAdd = new BookCategory
                    {
                        CategoryID = int.Parse(cat)
                        // BookID va fi setat automat de EF Core când adăugăm 'Book'
                    };
                    Book.BookCategories.Add(catToAdd);
                }
            }

            // Adăugăm cartea (cu tot cu categorii) în context
            _context.Book.Add(Book);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}