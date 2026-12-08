using InstanaErrorMonitor.Shared.Models;
using InstanaErrorMonitor.Shared.Services;
using Microsoft.AspNetCore.Mvc;

namespace InstanaErrorMonitor.Web.Controllers;

public class ErrorsController : Controller
{
    private readonly DatabaseService _db;
    private readonly InstanaService  _instana;

    public ErrorsController(DatabaseService db, InstanaService instana)
    {
        _db      = db;
        _instana = instana;
    }

    // GET /
    public async Task<IActionResult> Index(string? filter)
    {
        var all = string.IsNullOrEmpty(filter)
            ? await _db.GetAllAsync()
            : await _db.GetByStatusAsync(filter);

        ViewBag.Filter       = filter;
        ViewBag.DbOk         = await _db.TestAsync();
        ViewBag.InstanaOk    = await _instana.PingAsync();
        return View(all);
    }

    // GET /Errors/Add
    public IActionResult Add() => View(new ErrorRecord());

    // POST /Errors/Add
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(ErrorRecord model)
    {
        if (!ModelState.IsValid) return View(model);
        await _db.InsertAsync(model);
        TempData["Success"] = $"Error '{model.CodigoBanco}' insertado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    // POST /Errors/Delete
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string codigoBanco)
    {
        await _db.DeleteAsync(codigoBanco);
        TempData["Success"] = $"Registro '{codigoBanco}' eliminado.";
        return RedirectToAction(nameof(Index));
    }

    // POST /Errors/SendToInstana
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SendToInstana()
    {
        var errors   = await _db.GetByStatusAsync("ERR");
        var warnings = await _db.GetByStatusAsync("NA");
        var toSend   = errors.Concat(warnings).ToList();

        int sent = 0;
        foreach (var e in toSend)
            if (await _instana.SendEventAsync(e)) sent++;

        TempData["Success"] = $"{sent}/{toSend.Count} eventos enviados a Instana.";
        return RedirectToAction(nameof(Index));
    }

    // GET /Errors/StatusCheck  (AJAX)
    [HttpGet]
    public async Task<IActionResult> StatusCheck()
    {
        return Json(new
        {
            db      = await _db.TestAsync(),
            instana = await _instana.PingAsync()
        });
    }
}
