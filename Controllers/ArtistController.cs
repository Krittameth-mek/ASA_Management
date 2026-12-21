
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ASA_Management.Models;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace ASA_Management2.Controllers
{
    public class ArtistController : Controller
    {
        private readonly ASAContext DbContext;
        private readonly ILogger<ArtistController> Logger;

        public ArtistController(
            ASAContext dbContext,
            ILogger<ArtistController> logger)
        {
            DbContext = dbContext;
            Logger = logger;
        }
        public async Task<IActionResult> Index()
        {
            List<Artist> artists = await DbContext.Artists
                .Where(artist => !artist.IsDelete)
                .ToListAsync();

            return View(artists);
        }

        // เปิดหน้า Create Solo
        public IActionResult CreateSolo()
        {
            ViewData["ArtistType"] = "Solo";
            return View("Create", new Artist());
        }

        // บันทึก Solo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateSolo(Artist artist)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    DbContext.Artists.Add(artist);
                    await DbContext.SaveChangesAsync();

                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Error creating Solo Artist");
                    ModelState.AddModelError("", "ไม่สามารถบันทึก Artist ได้");
                }
            }

            ViewData["ArtistType"] = "Solo";
            return View("Create", artist);
        }

        // เปิดหน้า Create Band
        public async Task<IActionResult> CreateBand()
        {
            Artist artist = new Artist();

            artist.Members = new List<Artist>();

            await LoadArtistDropdownAsync();

            ViewData["ArtistType"] = "Band";
            return View("Create", artist);
        }

        // เพิ่มช่องสมาชิก
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddBandMember(Artist artist)
        {
            artist.Members.Add(new Artist());
            ModelState.Clear();
            await LoadArtistDropdownAsync();

            ViewData["ArtistType"] = "Band";
            return View("Create", artist);
        }

        // ลบช่องสมาชิก
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveBandMember(Artist artist, int index)
        {
            List<Artist> members = artist.Members.ToList();

            if (index >= 0 && index < members.Count)
            {
                members.RemoveAt(index);
            }

            artist.Members = members;
            ModelState.Clear();
            await LoadArtistDropdownAsync();

            ViewData["ArtistType"] = "Band";
            return View("Create", artist);
        }

        // บันทึก Band
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateBand(Artist artist)
        {
            for (int i = 0; i < artist.Members.Count; i++)
            {
                ModelState.Remove($"Members[{i}].Name");
            }
            if (ModelState.IsValid)
            {
                List<Artist> members = await GetSelectedMembersAsync(artist);

                if (ModelState.IsValid)
                {
                    try
                    {
                        artist.Members = members;

                        DbContext.Artists.Add(artist);
                        await DbContext.SaveChangesAsync();

                        return RedirectToAction("Index");
                    }
                    catch (Exception ex)
                    {
                        Logger.LogError(ex, "Error creating Band");
                        ModelState.AddModelError("", "ไม่สามารถสร้าง Band ได้");
                    }
                }
            }

            artist.Members = await LoadMemberRowsAsync(artist);
            await LoadArtistDropdownAsync();

            ViewData["ArtistType"] = "Band";
            return View("Create", artist);
        }

        // โหลดรายชื่อ Artist สำหรับ Dropdown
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

        // โหลดสมาชิกที่เลือกกลับมาแสดงใน View
        private async Task<List<Artist>> LoadMemberRowsAsync(Artist artist)
        {
            List<Artist> submittedRows = artist.Members.ToList();

            List<int> selectedIds = submittedRows
                .Select(member => member.Id)
                .Where(id => id > 0)
                .Distinct()
                .ToList();

            Dictionary<int, Artist> artists = await DbContext.Artists
                .Where(member =>
                    selectedIds.Contains(member.Id) &&
                    !member.IsDelete)
                .ToDictionaryAsync(member => member.Id);

            List<Artist> memberRows = new List<Artist>();

            foreach (Artist submittedMember in submittedRows)
            {
                if (artists.ContainsKey(submittedMember.Id))
                {
                    memberRows.Add(artists[submittedMember.Id]);
                }
                else
                {
                    memberRows.Add(new Artist
                    {
                        Id = submittedMember.Id
                    });
                }
            }

            return memberRows;
        }
        private async Task<List<Artist>> GetSelectedMembersAsync(Artist artist)
        {
            List<Artist> submittedRows = artist.Members.ToList();

            if (submittedRows.Count == 0)
            {
                ModelState.AddModelError(
                    "Members",
                    "Band ต้องมีสมาชิกอย่างน้อย 1 คน"
                );

                return new List<Artist>();
            }

            if (submittedRows.Any(member => member.Id <= 0))
            {
                ModelState.AddModelError(
                    "Members",
                    "กรุณาเลือกสมาชิกให้ครบทุกช่อง"
                );

                return new List<Artist>();
            }

            List<int> selectedIds = submittedRows
                .Select(member => member.Id)
                .ToList();

            if (selectedIds.Distinct().Count() != selectedIds.Count)
            {
                ModelState.AddModelError(
                    "Members",
                    "ไม่สามารถเลือกสมาชิกซ้ำกันได้"
                );

                return new List<Artist>();
            }
            Dictionary<int, Artist> artists = await DbContext.Artists
                .Where(member =>
                    selectedIds.Contains(member.Id) &&
                    !member.IsDelete)
                .ToDictionaryAsync(member => member.Id);

            if (artists.Count != selectedIds.Count)
            {
                ModelState.AddModelError(
                    "Members",
                    "พบ Artist ที่ไม่มีอยู่ในระบบหรือถูกลบไปแล้ว"
                );

                return new List<Artist>();
            }
            List<Artist> members = new List<Artist>();
            foreach (int id in selectedIds)
            {
                members.Add(artists[id]);
            }
            return members;
        }

        // เปิดหน้า Edit
        public async Task<IActionResult> Edit(int id)
        {
            Artist artist = await DbContext.Artists
                .Include(artist => artist.Members.Where(m=>!m.IsDelete))
                .FirstOrDefaultAsync(artist =>
                    artist.Id == id && !artist.IsDelete);

            if (artist == null)
            {
                return NotFound();
            }

            if (artist.Members.Count > 0)
            {
                await LoadArtistDropdownAsync();
                ViewData["IsEdit"] = true;
                return View("EditBand", artist);
            }
            return View("EditSolo", artist);
        }

        // แก้ไข Solo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditSolo(Artist artist)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    DbContext.Artists.Update(artist);
                    await DbContext.SaveChangesAsync();
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Error editing Solo Artist");
                    ModelState.AddModelError("", "ไม่สามารถแก้ไข Artist ได้");
                }
            }
            return View("EditSolo", artist);
        }

        // เพิ่มช่องสมาชิกในหน้า Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddBandMemberEdit(Artist artist)
        {
            artist.Members.Add(new Artist());
            ModelState.Clear();
            await LoadArtistDropdownAsync();

            ViewData["IsEdit"] = true;
            return View("EditBand", artist);
        }

        // ลบช่องสมาชิกในหน้า Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveBandMemberEdit(Artist artist, int index)
        {
            List<Artist> members = artist.Members.ToList();
            if (index >= 0 && index < members.Count)
            {
                members.RemoveAt(index);
            }
            artist.Members = members;
            ModelState.Clear();
            await LoadArtistDropdownAsync();

            ViewData["IsEdit"] = true;
            return View("EditBand", artist);
        }

        // บันทึกการแก้ไข Band
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditBand(Artist artist)
        {
            for (int i = 0; i < artist.Members.Count; i++)
            {
                ModelState.Remove($"Members[{i}].Name");
            }
            Artist existingArtist = await DbContext.Artists
                .Include(a => a.Members)
                .FirstOrDefaultAsync(a =>a.Id == artist.Id && !a.IsDelete);

            if (existingArtist == null)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                List<Artist> members = await GetSelectedMembersAsync(artist);

                if (ModelState.IsValid)
                {
                    try
                    {
                        existingArtist.Name = artist.Name;
                        existingArtist.Members.Clear();
                        foreach (Artist member in members)
                        {
                            existingArtist.Members.Add(member);
                        }
                        await DbContext.SaveChangesAsync();
                        return RedirectToAction("Index");
                    }
                    catch (Exception ex)
                    {
                        Logger.LogError(ex, "Error editing Band");
                        ModelState.AddModelError("", "ไม่สามารถแก้ไข Band ได้");
                    }
                }
            }

            artist.Members = await LoadMemberRowsAsync(artist);
            await LoadArtistDropdownAsync();

            ViewData["IsEdit"] = true;
            return View("EditBand", artist);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id){
            Artist TodeleteArtist = await DbContext.Artists
                .Include(a => a.Members)
                .Include(a=>a.Bands)
                .FirstOrDefaultAsync(a => a.Id == id && !a.IsDelete);
            if (TodeleteArtist == null) {
                return NotFound();
            }
            if (TodeleteArtist.Members.Count > 0)
            {
                TodeleteArtist.Members.Clear();
                TodeleteArtist.IsDelete = true;
            }
            else {
                TodeleteArtist.Bands.Clear();
                TodeleteArtist.IsDelete = true;
            }
            await DbContext.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
