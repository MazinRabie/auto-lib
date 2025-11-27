using ConsumeAPi_library_frontend.Models.DTOs;

using Microsoft.AspNetCore.Mvc;

public class BookController : Controller
{
    private readonly HttpClient _http;
    //private readonly string _apiBase = "http://localhost:5250/api/Books";
    private readonly string _apiBase = "https://lib-auto.runasp.net/api/Books";

    public BookController(IHttpClientFactory factory)
    {
        _http = factory.CreateClient();
    }

    // GET: Book
    public async Task<IActionResult> Index()
    {
        var books = await _http.GetFromJsonAsync<List<Book>>(_apiBase + "/all-books");
        return View(books);
    }

    // GET: Book/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Book/Create
    [HttpPost]
    public async Task<IActionResult> Create(BookDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        var response = await _http.PostAsJsonAsync(_apiBase, dto);
        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Failed to create book.");
            return View(dto);
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: Book/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var book = await _http.GetFromJsonAsync<BookDto>($"{_apiBase}/id/{id}");
        if (book == null)
            return NotFound();

        return View(book);
    }

    // POST: Book/Edit/5
    [HttpPost]
    public async Task<IActionResult> Edit(int id, BookDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        var response = await _http.PutAsJsonAsync($"{_apiBase}/{id}", dto);
        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Failed to update book.");
            return View(dto);
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: Book/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _http.GetFromJsonAsync<Book>($"{_apiBase}/id/{id}");
        if (book == null)
            return NotFound();

        return View(book);
    }

    // POST: Book/DeleteConfirmed
    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _http.DeleteAsync($"{_apiBase}/{id}");
        return RedirectToAction(nameof(Index));
    }

    // GET: Book/Search?id=5
    public async Task<IActionResult> Search(int id)
    {
        var book = await _http.GetFromJsonAsync<BookDto>($"{_apiBase}/{id}");
        if (book == null)
        {
            TempData["Error"] = "No book found with that ID.";
            return RedirectToAction(nameof(Index));
        }

        return View("Details", book);
    }

    // GET: Book/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var book = await _http.GetFromJsonAsync<Book>($"{_apiBase}/id/{id}");
        if (book == null)
            return NotFound();

        return View(book);
    }
}
