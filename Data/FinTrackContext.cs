using FinTrack.Models;

namespace FinTrack.Data
{
    public class FinTrackContext
    {
        private static List<Transaction> _transactions = new List<Transaction>
        {
            new Transaction { Id = 1, Description = "Salary", Amount = 5000, Type = TransactionType.Income, Category = "Salary", Date = DateTime.Now.AddDays(-5) },
            new Transaction { Id = 2, Description = "Groceries", Amount = 150, Type = TransactionType.Expense, Category = "Food", Date = DateTime.Now.AddDays(-3) },
            new Transaction { Id = 3, Description = "Electricity Bill", Amount = 80, Type = TransactionType.Expense, Category = "Utilities", Date = DateTime.Now.AddDays(-2) }
        };

        public List<Transaction> Transactions => _transactions;

        public void AddTransaction(Transaction transaction)
        {
            transaction.Id = _transactions.Any() ? _transactions.Max(t => t.Id) + 1 : 1;
            _transactions.Add(transaction);
        }

        public void DeleteTransaction(int id)
        {
            var transaction = _transactions.FirstOrDefault(t => t.Id == id);
            if (transaction != null)
            {
                _transactions.Remove(transaction);
            }
        }

        public Transaction? GetTransaction(int id)
        {
            return _transactions.FirstOrDefault(t => t.Id == id);
        }
    }
}
