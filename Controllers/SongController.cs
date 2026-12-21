using ASA_Management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;


namespace ASA_Management2.Controllers
{
    public class SongController : Controller
    {
        private readonly ASAContext DbContext;
        private readonly ILogger<ArtistController> Logger;

        public SongController(
            ASAContext dbContext,
            ILogger<ArtistController> logger)
        {
            DbContext = dbContext;
            Logger = logger;
        }
        public async Task<IActionResult> Index()
        {
            List<Song> songs = await DbContext.Songs
                .Where(Song => !Song.IsDelete)
                .ToListAsync();

            return View(songs);
        }
        public async Task<IActionResult> Create()
        {
            await LoadArtistDropdownAsync();
            return View("Create", new Song());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Song song)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    DbContext.Songs.Add(song);
                    await DbContext.SaveChangesAsync();

                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Error creating Song");
                    ModelState.AddModelError("", "ไม่สามารถบันทึก Song ได้");
                }
            }
            return View("Create", song);
        }
        private async Task LoadArtistDropdownAsync()
        {
            List<Artist> artists = await DbContext.Artists
                .Where(artist => !artist.IsDelete)
                .OrderBy(artist => artist.Name)
                .ToListAsync();

            ViewBag.Artists = new SelectList(
                artists,
                "Id",
                "Name"
            );
        }
    }
}
