
using ConsumeAPi_library_frontend.Models.DTOs;
using Microsoft.AspNetCore.Mvc;

public class BorrowController : Controller
{
    private readonly HttpClient _http;
    //private readonly string _apiBase = "http://localhost:5250/api/Books";
    private readonly string _apiBase = "https://lib-auto.runasp.net/api/Books";

    public BorrowController(IHttpClientFactory factory)
    {
        _http = factory.CreateClient();
    }

    // GET: Borrow/History
    public async Task<IActionResult> History()
    {
        var records = await _http.GetFromJsonAsync<List<BorrowRecordDto>>(
            $"{_apiBase}/all-records"
        );

        return View(records);
    }
}
