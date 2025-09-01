using Microsoft.AspNetCore.Mvc;
using BudgetBuddy.Data;
using BudgetBuddy.Models;

namespace MyBudget.Controllers
{
    public class TransactionController : Controller
    {
        private readonly JsonDataService _dataService;

        public TransactionController()
        {
            _dataService = new JsonDataService("Data/transactions.json");
        }

        public IActionResult Index()
        {
            var transactions = _dataService.GetTransactions();
            return View(transactions);
        }

        // GET: Transaction/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Transaction/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Transaction transaction)
        {
            if (ModelState.IsValid)
            {
                var transactions = _dataService.GetTransactions();
                transaction.Id = transactions.Count > 0 ? transactions.Max(t => t.Id) + 1 : 1;
                transactions.Add(transaction);
                _dataService.SaveTransactions(transactions);

                return RedirectToAction(nameof(Index));
            }
            return View(transaction);
        }
    }
}
