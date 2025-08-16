using ContactsManager.Models;

namespace ContactsManager.Data
{
    public static class DbInitializer
    {
        public static void Seed(ApplicationDbContext db)
        {
            if (db.Contacts.Any()) return;

            db.Contacts.AddRange(
                new Contact { ContactName = "Alice Nguyen", ContactNumber = "+84-912345678", GroupName = "HR", HireDate = DateTime.Today.AddDays(-90), Birthday = new DateTime(1996, 5, 10) },
                new Contact { ContactName = "Bob Tran", ContactNumber = "+84-934567890", GroupName = "IT", HireDate = DateTime.Today.AddDays(-30), Birthday = new DateTime(1994, 1, 20) },
                new Contact { ContactName = "Charlie Pham", ContactNumber = "+84-988888888", GroupName = "Sales", HireDate = DateTime.Today.AddDays(-10), Birthday = new DateTime(1992, 9, 1) }
            );
            db.SaveChanges();
        }
    }
}