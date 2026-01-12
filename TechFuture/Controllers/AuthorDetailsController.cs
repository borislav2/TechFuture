using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechFuture.Data;
using TechFuture.Models;

namespace TechFuture.Controllers
{
    public class AuthorDetailsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AuthorDetailsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: AuthorDetails
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.AuthorDetails.Include(a => a.User);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: AuthorDetails/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var authorDetails = await _context.AuthorDetails
                .Include(a => a.User)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (authorDetails == null)
            {
                return NotFound();
            }

            return View(authorDetails);
        }

        // GET: AuthorDetails/Create
        public IActionResult Create()
        {
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "UserName");
            return View();
        }

        // POST: AuthorDetails/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Biography,Nickname,UserId")] AuthorDetails authorDetails)
        {
            if (ModelState.IsValid)
            {
                _context.Add(authorDetails);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Id", authorDetails.UserId);
            return View(authorDetails);
        }

        // GET: AuthorDetails/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var authorDetails = await _context.AuthorDetails.FindAsync(id);
            if (authorDetails == null)
            {
                return NotFound();
            }
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Id", authorDetails.UserId);
            return View(authorDetails);
        }

        // POST: AuthorDetails/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Biography,Nickname,UserId")] AuthorDetails authorDetails)
        {
            if (id != authorDetails.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(authorDetails);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AuthorDetailsExists(authorDetails.Id))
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
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Id", authorDetails.UserId);
            return View(authorDetails);
        }

        // GET: AuthorDetails/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var authorDetails = await _context.AuthorDetails
                .Include(a => a.User)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (authorDetails == null)
            {
                return NotFound();
            }

            return View(authorDetails);
        }

        // POST: AuthorDetails/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var authorDetails = await _context.AuthorDetails.FindAsync(id);
            if (authorDetails != null)
            {
                _context.AuthorDetails.Remove(authorDetails);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AuthorDetailsExists(int id)
        {
            return _context.AuthorDetails.Any(e => e.Id == id);
        }
    }
}
