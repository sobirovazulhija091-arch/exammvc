using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using Microsoft.Extensions.Caching.Memory;

public class TagController(TagRepo tagRepo):Controller
{
     private readonly TagRepo repo =  tagRepo;
     public async Task<IActionResult> Index()
    {
        var response = await repo.Get();
        return View(response.Data ?? new List<Tag>());
    }
    public IActionResult Create()
    {
        return View();
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TagDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        await repo.Add(dto);
        return RedirectToAction(nameof(Index));
    }

    }