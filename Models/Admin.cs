using System.Security.Cryptography;
using System.Xml.Linq;

namespace Task14.Models
{
    public class Admin
    {
        private static int _counter = 0;
        public int Id { get; private set; }
        public string Name { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public Admin(string name, string password)
        {
            _counter++;
            Id = _counter;
            Name = name;
            Password = password;
            Role = "Admin";
        }


        public static void ShowAllAccounts()
        {
            foreach (Account account in Bank._accounts)
            {
                    Console.WriteLine($"Ad: {account.Name} - Yaş: {account.Age} - Hesab rəqəmi: {account.AccountNumber} - Balans: {account.Balance} - Transfer Limiti: {account.TransferLimit}");
            }
        }
        public static void DeleteAccount(int id)
        {
            //foreach (Account account in Bank._accounts)
            //{
            //    if(account.Id == id)
            //    {
            //        Bank._accounts.Remove(account);
            //    }
            //}
            Account accToRemove = Bank._accounts.FirstOrDefault(a => a.Id == id);
            if (accToRemove != null)
            {
                Bank._accounts.Remove(accToRemove);
                Console.WriteLine($"{accToRemove.Name} silindi!");
                Bank.SaveAccounts();
            }
            else
            {
                Console.WriteLine("Belə bir account tapılmadı!");
            }
        }
    }
}
