using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Task14.Models
{
    public static class Bank
    {
        public static List<Account> _accounts = new List<Account>();
        public static List<Admin> Admins = new List<Admin>();

        private static string _filePath = "accounts.json";
        static Bank()
        {
            LoadAccounts();
            EnsureDefaultAdmin();
        }

        public static void RegisterAccount()
        {
            Console.Write("Adınızı daxil edin: ");
            string name = Console.ReadLine();

            Console.Write("Yaşınızı daxil edin: ");
            byte age = byte.Parse(Console.ReadLine());

            Console.Write("Parol daxil edin: ");
            string password = Console.ReadLine();

            Console.Write("Parolu təsdiqləyin: ");
            string confirmPassword = Console.ReadLine();

            Account account = new Account(name, age, password, confirmPassword);
            _accounts.Add(account);

            SaveAccounts();
            Console.Clear();
            Console.WriteLine("Hesab yaradıldı.");
        }

        public static object Login()
        {
            Console.Write("Ad: ");
            string name = Console.ReadLine();

            Console.Write("Parol: ");
            string password = Console.ReadLine();

            var account = Bank._accounts.FirstOrDefault(a => a.Name == name && a.Password == password);
            if (account != null)
            {
                Console.Clear();
                Console.WriteLine($"Xoş gəlmisiniz, {account.Name}!");
                return account; 
            }

            var admin = Bank.Admins.FirstOrDefault(a => a.Name == name && a.Password == password);
            if (admin != null)
            {
                Console.Clear();
                Console.WriteLine($"Xoş gəlmisiniz, Admin {admin.Name}!");
                return admin; 
            }

            Console.WriteLine("Yanlış istifadəçi adı və ya parol!");
            return null;
        }

        private static void EnsureDefaultAdmin()
        {
            if (!Bank.Admins.Any())
            {
                Admin admin = new Admin("admin", "12345");
                Bank.Admins.Add(admin);
            }
        }
        public static void SaveAccounts()
        {
            string json = JsonSerializer.Serialize(_accounts, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            File.WriteAllText(_filePath, json);
        }

        public static void LoadAccounts()
        {
            if (File.Exists(_filePath))
            {
                string json = File.ReadAllText(_filePath);
                var loadedAccounts = JsonSerializer.Deserialize<List<Account>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (loadedAccounts != null && loadedAccounts.Count > 0)
                {
                    _accounts = loadedAccounts;

                    int maxId = _accounts.Max(a => a.Id);
                    typeof(Account)
                        .GetField("_counter", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)
                        .SetValue(null, maxId);
                }
                else
                {
                    _accounts = new List<Account>();
                }
            }
            else
            {
                _accounts = new List<Account>();
            }
        }
    }
}
