using ConsumeAPi_library_frontend.Models.DTOs;
using Microsoft.AspNetCore.Mvc;

public class UserController : Controller
{
    private readonly HttpClient _http;
    private readonly string _apiBase = "https://lib-auto.runasp.net/api/Users";
    //private readonly string _apiBase = "http://localhost:5250/api/Users";

    public UserController(IHttpClientFactory factory)
    {
        _http = factory.CreateClient();
    }

    // ------------------------------
    // GET: User
    // ------------------------------
    public async Task<IActionResult> Index()
    {
        var users = await _http.GetFromJsonAsync<List<UserDto>>(_apiBase + "/all-Users");
        return View(users);
    }

    // ------------------------------
    // GET: User/Create
    // ------------------------------
    public IActionResult Create()
    {
        return View();
    }

    // ------------------------------
    // POST: User/Create
    // ------------------------------
    [HttpPost]
    public async Task<IActionResult> Create(CreateUserDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        var response = await _http.PostAsJsonAsync(_apiBase, dto);

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Failed to create user.");
            return View(dto);
        }

        return RedirectToAction(nameof(Index));
    }

    // ------------------------------
    // GET: User/Edit/5
    // ------------------------------
    public async Task<IActionResult> Edit(string rfid)
    {
        var user = await _http.GetFromJsonAsync<UserDto>($"{_apiBase}/{rfid}");
        if (user == null)
            return NotFound();


        ViewBag.UserId = user.UserId;
        return View(user);
    }

    // ------------------------------
    // POST: User/Edit/5
    // ------------------------------
    [HttpPost]
    public async Task<IActionResult> Edit(string UserRfid, UserDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        var response = await _http.PutAsJsonAsync($"{_apiBase}/{UserRfid}", dto);

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Failed to update user.");
            return View(dto);
        }

        return RedirectToAction(nameof(Index));
    }

    // ------------------------------
    // GET: User/Delete/5
    // ------------------------------
    public async Task<IActionResult> Delete(string rfid)
    {
        var user = await _http.GetFromJsonAsync<UserDto>($"{_apiBase}/{rfid}");
        if (user == null)
            return NotFound();

        return View(user);
    }

    // ------------------------------
    // POST: User/DeleteConfirmed
    // ------------------------------
    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(string UserRfid)
    {
        var response = await _http.DeleteAsync($"{_apiBase}/{UserRfid}");

        return RedirectToAction(nameof(Index));
    }

    // ------------------------------
    // GET: User/Search?uid=xxxx
    // ------------------------------
    public async Task<IActionResult> Search(string rfid)
    {
        if (string.IsNullOrWhiteSpace(rfid))
            return RedirectToAction(nameof(Index));

        var user = await _http.GetFromJsonAsync<UserDto>($"{_apiBase}/{rfid}");

        if (user == null)
        {
            TempData["Error"] = "No user found with that RFID.";
            return RedirectToAction(nameof(Index));
        }

        return View("Details", user);
    }

    // ------------------------------
    // GET: User/Details/5
    // ------------------------------
    public async Task<IActionResult> Details(string rfid)
    {
        var user = await _http.GetFromJsonAsync<UserDto>($"{_apiBase}/{rfid}");
        if (user == null)
            return NotFound();

        return View(user);
    }
}
