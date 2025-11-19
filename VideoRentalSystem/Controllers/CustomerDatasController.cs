using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VideoRentalSystem.Data;

namespace VideoRentalSystem.Controllers
{
    public class CustomerDatasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CustomerDatasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: CustomerDatas
        public async Task<IActionResult> Index()
        {
            return View(await _context.Customers.ToListAsync());
        }

        // GET: CustomerDatas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customerData = await _context.Customers
                .FirstOrDefaultAsync(m => m.Id == id);
            if (customerData == null)
            {
                return NotFound();
            }

            return View(customerData);
        }

        // GET: CustomerDatas/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CustomerDatas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FirstName,LastName,ContactNumber,Address,Email,AccountStatus")] CustomerData customerData)
        {
            if (ModelState.IsValid)
            {
                _context.Add(customerData);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(customerData);
        }

        // GET: CustomerDatas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customerData = await _context.Customers.FindAsync(id);
            if (customerData == null)
            {
                return NotFound();
            }
            return View(customerData);
        }

        // POST: CustomerDatas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FirstName,LastName,ContactNumber,Address,Email,AccountStatus")] CustomerData customerData)
        {
            if (id != customerData.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(customerData);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CustomerDataExists(customerData.Id))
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
            return View(customerData);
        }

        // GET: CustomerDatas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customerData = await _context.Customers
                .FirstOrDefaultAsync(m => m.Id == id);
            if (customerData == null)
            {
                return NotFound();
            }

            return View(customerData);
        }

        // POST: CustomerDatas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var customerData = await _context.Customers.FindAsync(id);
            if (customerData != null)
            {
                _context.Customers.Remove(customerData);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CustomerDataExists(int id)
        {
            return _context.Customers.Any(e => e.Id == id);
        }
    }
}
