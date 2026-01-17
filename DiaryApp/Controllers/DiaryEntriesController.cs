// Controllers/DiaryController.cs
using DiaryApp.Data;
using DiaryApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace DiaryApp.Controllers
{
    public class DiaryEntriesController : Controller
    {

        private readonly ApplicationDbContext _db;

        public DiaryEntriesController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: Diary
        public IActionResult Index()
        {
            // Replace this with your actual data retrieval logic
            List<DiaryEntry> objDiaryEntryList = _db.DiaryEntries.ToList();

            //{
            //    new DiaryEntry { Id = 1, Title = "Went Hiking1", Content = "I went hiking with joe", DateCreated = new DateTime(2024, 1, 2) },
            //    new DiaryEntry { Id = 2, Title = "coding babbyy", Content = "coded a bunch of stuff", DateCreated = new DateTime(2024, 5, 7) },
            //    new DiaryEntry { Id = 3, Title = "Hiking with Jannick", Content = "Geiler tag am chillen", DateCreated = new DateTime(2024, 5, 8) },
            //    new DiaryEntry { Id = 4, Title = "123", Content = "123", DateCreated = new DateTime(2024, 5, 13) }
            //};

            return View(objDiaryEntryList);
        }

        public IActionResult Create()
        {
            return View();

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Content,DateCreated")] DiaryEntry diaryEntry)
        {

                if (ModelState.IsValid)
                {
                    _db.Add(diaryEntry);
                    await _db.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                return View(diaryEntry);
        }

        // Add other actions: Create, Edit, Delete

        [HttpGet]
        
        public IActionResult Edit(int? id)
        {

                if (id == null || id == 0)
                {
                    return NotFound();
                }

                DiaryEntry? diaryEntry = _db.DiaryEntries.Find(id);
                if (diaryEntry == null)
                {
                    return NotFound();
                }

               return View(diaryEntry);  
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(DiaryEntry diaryEntry)
        {

            if (ModelState.IsValid)
            {
                _db.Update(diaryEntry);
                _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(diaryEntry);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            DiaryEntry? diaryEntry = _db.DiaryEntries.Find(id);
            if (diaryEntry == null)
            {
                return NotFound();
            }

            return View(diaryEntry);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(DiaryEntry diaryEntry)
        {
            if (ModelState.IsValid)
            {
                _db.Remove(diaryEntry);
                _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(diaryEntry);
        }


    }
}