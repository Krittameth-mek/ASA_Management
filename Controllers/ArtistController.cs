using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ASA_Management.Models;


namespace ASA_Management.Controllers
{
    public class ArtistController : Controller
    {
        public readonly ASAContext DbContext;
        public ArtistController(ASAContext dbContext)
        {
            DbContext = dbContext;
        }
        public IActionResult Index()
        {   
            ASAContext db = new ASAContext();
            List<Artist> Artist = db.Artists
                .Where((Artist artist) => !artist.IsDelete)
                .ToList(); 
            return View(Artist);
        }
        public IActionResult CreateSolo()
        {
            Artist artist = new Artist();
            ViewData["ArtistType"] = "Solo";
            return View("Create", artist);
        }
        [HttpPost]
        public IActionResult CreateSolo(Artist artist)
        {
            if (ModelState.IsValid) 
            {
                DbContext.Add(artist);
                DbContext.SaveChanges();
                return RedirectToAction("Index");
            }

            var validationErrors = ModelState.Values
                .SelectMany(value => value.Errors)
                .Select(error => error.ErrorMessage);
            throw new InvalidOperationException(string.Join("; ", validationErrors));
        }
        public IActionResult CreateBand()
        {
            Artist artist = new Artist();
            artist.Members = new List<Artist>();
            ViewData["ArtistType"] = "Band";
            return View("Create", artist);
        }
        public async Task<IActionResult> SearchArtists(string? q, List<int>? selectedIds)
        {
            if (string.IsNullOrWhiteSpace(q))
                return Json(Array.Empty<object>());

            if (selectedIds == null)
            {
                selectedIds = new List<int>();
            }

            List<Artist> artists = await DbContext.Artists
                .Where(a => !a.IsDelete && a.Name.Contains(q) && !selectedIds.Contains(a.Id))
                .OrderBy(a => a.Name)
                .Take(5)
                .ToListAsync();

            return Json(artists);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddBandMember(Artist artist)//เพิ่ม artist ก้อนใหญ่เข้ามาแทน
        {
            artist.Members = await LoadMemberRowsAsync(artist);
            artist.Members.Add(new Artist());

            ViewData["ArtistType"] = "Band";
            return View("Create", artist);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddBandMemberEdit(Artist artist)
        {
            artist.Members = await LoadMemberRowsAsync(artist);
            artist.Members.Add(new Artist());

            ViewData["ArtistType"] = "Band";
            ViewData["IsEdit"] = true;
            return View("EditBand", artist);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveBandMember(Artist artist,int index)//เพิ่ม artist ก้อนใหญ่เข้ามาแทน
        {
            var members = artist.Members.ToList();
            members.RemoveAt(index);
            artist.Members = members;
            artist.Members = await LoadMemberRowsAsync(artist);

            ViewData["ArtistType"] = "Band";
            return View("Create", artist);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveBandMemberEdit(Artist artist, int index)
        {
            var members = artist.Members.ToList();
            members.RemoveAt(index);
            artist.Members = members;
            artist.Members = await LoadMemberRowsAsync(artist);

            ViewData["ArtistType"] = "Band";
            ViewData["IsEdit"] = true;
            return View("EditBand", artist);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateBand(Artist artist)//เพิ่ม artist ก้อนใหญ่เข้ามาแทน
        {
            var selectedIds = artist.Members
                .Select(member => member.Id)
                .Where(id => id > 0)
                .ToList();
            var members = await DbContext.Artists
                .Where(member => selectedIds.Contains(member.Id) && !member.IsDelete)
                .ToListAsync();

            if (members.Count == 0)
            {
                throw new InvalidOperationException("กรุณาเลือกสมาชิกอย่างน้อย 1 คน");
            }

            artist.Members = members;
            DbContext.Artists.Add(artist);
            await DbContext.SaveChangesAsync();

            return RedirectToAction("Index");
        }
        private async Task<List<Artist>> LoadMemberRowsAsync(Artist artist)
        {
            var submittedRows = artist.Members.ToList();
            var ids = submittedRows
                .Select(member => member.Id)
                .Where(id => id > 0)
                .ToList();

            var artists = await DbContext.Artists
                .Where(a => ids.Contains(a.Id) && !a.IsDelete)
                .ToDictionaryAsync(a => a.Id);

            var memberRows = new List<Artist>();

            foreach (var submittedMember in submittedRows)
            {
                if (submittedMember.Id > 0 && artists.ContainsKey(submittedMember.Id))
                {
                    memberRows.Add(artists[submittedMember.Id]);
                }
                else
                {
                    memberRows.Add(new Artist { Id = submittedMember.Id });
                }
            }

            return memberRows;
        }
        public IActionResult Edit(int id) {
            Artist artist = DbContext.Artists
                .Include(a => a.Members)
                .FirstOrDefault((Artist artist) => artist.Id == id && !artist.IsDelete);
            if (artist == null)
            {
                return NotFound();
            }

            if (artist.Members.Count > 0)
            {
                return View("EditBand", artist);
            }
            return View("EditSolo", artist);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditSolo(Artist artist)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    DbContext.Artists.Update(artist);
                    DbContext.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (DbUpdateConcurrencyException)
                {
                    return NotFound();
                }
            }

            var validationErrors = ModelState.Values
                .SelectMany(value => value.Errors)
                .Select(error => error.ErrorMessage);
            throw new InvalidOperationException(string.Join("; ", validationErrors));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditBand(Artist artist)
        {
            var selectedIds = artist.Members
                .Select(member => member.Id)
                .Where(id => id > 0)
                .ToList();
            var members = await DbContext.Artists
                .Where(member => selectedIds.Contains(member.Id) && !member.IsDelete)
                .ToListAsync();

            if (members.Count == 0)
            {
                throw new InvalidOperationException("กรุณาเลือกสมาชิกอย่างน้อย 1 คน");
            }

            var existingArtist = await DbContext.Artists
                .Include(a => a.Members)
                .FirstOrDefaultAsync(a => a.Id == artist.Id && !a.IsDelete);

            if (existingArtist == null)//กรณีที่โดน delete จากอีกคนขณะกำลังแก้ไข
            {
                return NotFound();
            }

            existingArtist.Name = artist.Name;
            existingArtist.Members.Clear();
            foreach (var member in members)
            {
                existingArtist.Members.Add(member);
            }

            await DbContext.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
