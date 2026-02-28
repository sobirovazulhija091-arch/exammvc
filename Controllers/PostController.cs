using Microsoft.AspNetCore.Mvc;

public class PostController(PostRepo postRepo) : Controller
{
    private readonly PostRepo repo = postRepo;

    public async Task<IActionResult> Index()
    {
        var response = await repo.Get();
        return View(response.Data ?? new List<Post>());
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PostDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        await repo.Add(dto);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> GetById(int id)
    {
        var response = await repo.GetById(id);
        if (response.Data == null) return NotFound();

        return View(response.Data);
    }

    public async Task<IActionResult> Update(int id)
    {
        var response = await repo.GetById(id);
        if (response.Data == null) return NotFound();

        var dto = new PostDto
        {
            Title = response.Data.Title,
            Description = response.Data.Description
        };

        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, PostDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        var response = await repo.Update(id, dto);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var response = await repo.Delete(id);
        return RedirectToAction(nameof(Index));
    }
}
