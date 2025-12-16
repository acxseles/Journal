using Journal.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Journal.Models;

namespace Journal.Pages
{
    public class IndexModel : PageModel
    {
        private readonly JournalService _service;

        public IndexModel(JournalService service)
        {
            _service = service;
        }

        public List<ClassJournal> Journals { get; set; } = new();

        [BindProperty]
        public ClassJournal NewJournal { get; set; } = new();

        public async Task OnGetAsync()
        {
            Journals = await _service.GetAllAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await _service.AddAsync(NewJournal);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(string id)
        {
            await _service.DeleteAsync(id);
            return RedirectToPage();
        }
    }
}
