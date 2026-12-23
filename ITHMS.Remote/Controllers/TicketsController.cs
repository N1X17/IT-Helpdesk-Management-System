using System.Net;
using ITHMS.Remote.Models;
using ITHMS.Remote.Services;
using Microsoft.AspNetCore.Mvc;

namespace ITHMS.Remote.Controllers;

public class TicketsController : Controller
{
    private readonly HelpdeskApiClient api;

    public TicketsController(HelpdeskApiClient api)
    {
        this.api = api;
    }

    private string? Token => HttpContext.Session.GetString("AccessToken");

    [HttpGet]
    public IActionResult Login() => View(new LoginInput());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginInput input)
    {
        if (!ModelState.IsValid) return View(input);
        try
        {
            var result = await api.LoginAsync(input);
            HttpContext.Session.SetString("AccessToken", result.AccessToken);
            return RedirectToAction(nameof(Index));
        }
        catch (ApiException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(input);
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search)
    {
        if (Token == null) return RedirectToAction(nameof(Login));
        ViewBag.Search = search;
        try { return View(await api.SearchAsync(Token, search)); }
        catch (ApiException ex)
        {
            if (ex.StatusCode == HttpStatusCode.Unauthorized) return Expired();
            ViewBag.Error = ex.Message;
            return View(new List<TicketRow>());
        }
    }

    [HttpGet]
    public IActionResult Create()
    {
        if (Token == null) return RedirectToAction(nameof(Login));
        return TicketForm(new TicketInput(), null);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TicketInput input)
    {
        if (Token == null) return RedirectToAction(nameof(Login));
        if (!ModelState.IsValid) return TicketForm(input, null);
        try
        {
            await api.CreateAsync(Token, input);
            TempData["Message"] = "Ticket created successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (ApiException ex)
        {
            if (ex.StatusCode == HttpStatusCode.Unauthorized) return Expired();
            ModelState.AddModelError("", ex.Message);
            return TicketForm(input, null);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        if (Token == null) return RedirectToAction(nameof(Login));
        try
        {
            var ticket = await api.GetAsync(Token, id);
            if (ticket.Status != TicketStatus.Open)
            {
                TempData["Error"] = "Only open tickets can be edited.";
                return RedirectToAction(nameof(Index));
            }
            return TicketForm(new TicketInput
            {
                Title = ticket.Title, Description = ticket.Description,
                Category = ticket.Category, Priority = ticket.Priority
            }, id);
        }
        catch (ApiException ex) { return ListError(ex); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TicketInput input)
    {
        if (Token == null) return RedirectToAction(nameof(Login));
        if (!ModelState.IsValid) return TicketForm(input, id);
        try
        {
            await api.UpdateAsync(Token, id, input);
            TempData["Message"] = "Ticket updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (ApiException ex)
        {
            if (ex.StatusCode == HttpStatusCode.Unauthorized) return Expired();
            ModelState.AddModelError("", ex.Message);
            return TicketForm(input, id);
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (Token == null) return RedirectToAction(nameof(Login));
        try
        {
            await api.DeleteAsync(Token, id);
            TempData["Message"] = "Ticket deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (ApiException ex) { return ListError(ex); }
    }

    private IActionResult TicketForm(TicketInput input, int? id)
    {
        ViewBag.TicketId = id;
        return View("Form", input);
    }

    private IActionResult Expired()
    {
        HttpContext.Session.Clear();
        TempData["Error"] = "Your session expired. Please log in again.";
        return RedirectToAction(nameof(Login));
    }

    private IActionResult ListError(ApiException ex)
    {
        if (ex.StatusCode == HttpStatusCode.Unauthorized) return Expired();
        TempData["Error"] = ex.Message;
        return RedirectToAction(nameof(Index));
    }
}
