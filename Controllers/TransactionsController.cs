using Microsoft.AspNetCore.Mvc;
using FinTrack.Data;
using FinTrack.Models;

namespace FinTrack.Controllers
{
    public class TransactionsController : Controller
    {
        private readonly FinTrackContext _context;

        public TransactionsController(FinTrackContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var transactions = _context.Transactions.OrderByDescending(t => t.Date).ToList();
            return View(transactions);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Transaction transaction)
        {
            if (ModelState.IsValid)
            {
                _context.AddTransaction(transaction);
                return RedirectToAction(nameof(Index));
            }
            return View(transaction);
        }

        public IActionResult Delete(int id)
        {
            _context.DeleteTransaction(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
