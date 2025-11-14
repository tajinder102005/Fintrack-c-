using Microsoft.AspNetCore.Mvc;
using FinTrack.Data;
using FinTrack.Models;

namespace FinTrack.Controllers
{
    public class HomeController : Controller
    {
        private readonly FinTrackContext _context;

        public HomeController(FinTrackContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var transactions = _context.Transactions;
            
            var totalIncome = transactions.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount);
            var totalExpense = transactions.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);
            var balance = totalIncome - totalExpense;

            ViewBag.TotalIncome = totalIncome;
            ViewBag.TotalExpense = totalExpense;
            ViewBag.Balance = balance;
            ViewBag.RecentTransactions = transactions.OrderByDescending(t => t.Date).Take(5).ToList();

            return View();
        }
    }
}
