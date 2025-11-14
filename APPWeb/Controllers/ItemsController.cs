using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using APPWeb.Models;
using APPWeb.Database;

namespace APPWeb.Controllers
{
    public class ItemsController : Controller
    {
        private readonly IDatabaseRepo _repo;

        public ItemsController(IDatabaseRepo repo)
        {
            _repo = repo;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _repo.GetAll());
        }

        public async Task<IActionResult> Details(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var item = await _repo.GetById(id);
            if (item == null)
            {
                return NotFound();
            }

            return View(item);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name")] Item item)
        {
            if (ModelState.IsValid)
            {
                await _repo.Add(item);
                return RedirectToAction(nameof(Index));
            }
            return View(item);
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var item = await _repo.GetById(id);
            if (item == null)
            {
                return NotFound();
            }
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name")] Item item)
        {
            if (id != item.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _repo.Update(item);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await ItemExists(item.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(item);
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var item = await _repo.GetById(id);
            if (item == null)
            {
                return NotFound();
            }

            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _repo.GetById(id);
            if (item != null)
            {
                await _repo.Delete(item);
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> ItemExists(int id)
        {
            return await _repo.GetById(id) != null;
        }
    }
}
