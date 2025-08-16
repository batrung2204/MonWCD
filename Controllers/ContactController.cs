using System;
using System.Linq;
using System.Threading.Tasks;
using ContactsManager.Data;
using ContactsManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContactsManager.Controllers
{
    public class ContactsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ContactsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Contacts
        // Supports sorting by name and searching by name/number/group
        public async Task<IActionResult> Index(string? sortOrder, string? search)
        {
            ViewData["NameSortParm"] = String.IsNullOrEmpty(sortOrder) ? "name_desc" : ""; // toggle
            ViewData["CurrentFilter"] = search;

            var query = _context.Contacts.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(c =>
                    c.ContactName.ToLower().Contains(term) ||
                    c.ContactNumber.ToLower().Contains(term) ||
                    (c.GroupName != null && c.GroupName.ToLower().Contains(term))
                );
            }

            query = sortOrder == "name_desc"
                ? query.OrderByDescending(c => c.ContactName)
                : query.OrderBy(c => c.ContactName);

            var list = await query.AsNoTracking().ToListAsync();
            return View(list);
        }

        // GET: Contacts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var contact = await _context.Contacts.FirstOrDefaultAsync(m => m.Id == id);
            if (contact == null) return NotFound();
            return View(contact);
        }

        // GET: Contacts/Create
        public IActionResult Create() => View();

        // POST: Contacts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ContactName,ContactNumber,GroupName,HireDate,Birthday")] Contact contact)
        {
            // Server-side unique validation
            if (await _context.Contacts.AnyAsync(c => c.ContactName == contact.ContactName))
            {
                ModelState.AddModelError(nameof(Contact.ContactName), "Contact Name must be unique.");
            }

            if (!ModelState.IsValid) return View(contact);

            try
            {
                _context.Add(contact);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Contact added successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                // In case unique index triggers or DB errors occur
                ModelState.AddModelError(string.Empty, "Unable to save changes. Ensure the name is unique and data is valid.");
                Console.Error.WriteLine(ex);
                return View(contact);
            }
        }

        // GET: Contacts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null) return NotFound();
            return View(contact);
        }

        // POST: Contacts/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ContactName,ContactNumber,GroupName,HireDate,Birthday")] Contact contact)
        {
            if (id != contact.Id) return NotFound();

            // Unique name except itself
            if (await _context.Contacts.AnyAsync(c => c.ContactName == contact.ContactName && c.Id != contact.Id))
            {
                ModelState.AddModelError(nameof(Contact.ContactName), "Contact Name must be unique.");
            }

            if (!ModelState.IsValid) return View(contact);

            try
            {
                _context.Update(contact);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Contact updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await ContactExists(contact.Id)) return NotFound();
                throw;
            }
            catch (DbUpdateException ex)
            {
                ModelState.AddModelError(string.Empty, "Unable to save changes. Ensure the name is unique and data is valid.");
                Console.Error.WriteLine(ex);
                return View(contact);
            }
        }

        // GET: Contacts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var contact = await _context.Contacts.FirstOrDefaultAsync(m => m.Id == id);
            if (contact == null) return NotFound();
            return View(contact);
        }

        // POST: Contacts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact != null)
            {
                _context.Contacts.Remove(contact);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Contact deleted.";
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> ContactExists(int id)
            => await _context.Contacts.AnyAsync(e => e.Id == id);
    }
}