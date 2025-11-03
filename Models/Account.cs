using System;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Task14.Exceptions;

namespace Task14.Models
{
    public class Account 
    {
        private static Random _random = new Random();
        private static int _counter = 0;
        [JsonInclude]
        public int Id { get;  set; }
        public string Name { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public byte Age { get; set; }
        public string AccountNumber { get; set; }
        public double Balance { get; set; } 
        public double TransferLimit { get; set; }
        public Account() { }
        public Account(string name,byte age, string password, string confirmPassword) 
        {
            _counter++;
            Id = _counter;
            if (age < 18 || age > 125)
            {
                throw new InvalidAgeException("18 yaşdan az şəxslər qeydiyyatdan keçə bilməz!!!");
            }
            if (string.IsNullOrWhiteSpace(name) || !Regex.IsMatch(name, @"^[\p{L}\s]+$"))
            {
                throw new InvalidNameException("Adda boşluq və ya simvollar istifadə edilə bilməz!!!");
            }
            if(string.IsNullOrWhiteSpace(password) ||password.Length < 8 ||!char.IsLetterOrDigit(password[0]))
            {
                throw new InvalidPasswordException("Parol simvol ilə başlaya bilməz, uzunluğu ən az 8 simvol olmalıdır!!!");
            }
            if (confirmPassword == password)
            {
                Password = password;
            }
            Age = age;
            Name = name;
            AccountNumber = GenerateAccountNumber();
            Balance = 0;
            TransferLimit = 5000;
            Role = "Account";
        }
        public void Deposit(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Məbləğ 0-dan böyük olmalıdır!");
                return;
            }

            Balance += amount;
            Bank.SaveAccounts();
            Console.WriteLine($"{amount} AZN hesabınıza əlavə olundu. Yeni balans: {Balance} AZN");
        }
        public void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Məbləğ 0-dan böyük olmalıdır!");
                return;
            }

            if (amount > Balance)
            {
                Console.WriteLine("Balansınız kifayət deyil!");
                return;
            }

            Balance -= amount;
            Bank.SaveAccounts();

            Console.WriteLine($"{amount} AZN hesabınızdan çıxarıldı. Qalan balans: {Balance} AZN");
        }
        public void Transfer(string senderNumber, string recieverNumber, double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Məbləğ 0-dan böyük olmalıdır!");
                return;
            }

            if (senderNumber == recieverNumber)
            {
                Console.WriteLine("Öz hesabınıza pul göndərə bilməzsiniz!");
                return;
            }

            var sender = Bank._accounts.FirstOrDefault(a => a.AccountNumber == senderNumber);
            var reciever = Bank._accounts.FirstOrDefault(a => a.AccountNumber == recieverNumber);

            if (sender == null)
            {
                Console.WriteLine("Göndərən hesab tapılmadı!");
                return;
            }

            if (reciever == null)
            {
                Console.WriteLine("Hədəf hesab tapılmadı!");
                return;
            }

            if (amount > sender.TransferLimit)
            {
                Console.WriteLine($"Transfer limitinizi ({sender.TransferLimit} AZN) aşmısınız!");
                return;
            }

            if (amount > sender.Balance)
            {
                Console.WriteLine("Balansınız kifayət deyil!");
                return;
            }

            sender.Balance -= amount;
            reciever.Balance += amount;
            sender.TransferLimit -= amount;
            Bank.SaveAccounts();
            Console.WriteLine($"{amount} AZN uğurla {reciever.Name} hesabına göndərildi.");
            Console.WriteLine($"Sizin yeni balansınız: {sender.Balance} AZN");
        }
        private string GenerateAccountNumber()
        {
            string prefix = "41697388";
            string suffix = "";
            for (int i = 0; i < 8; i++)
            {
                suffix += _random.Next(0, 10).ToString();
            }
            return prefix + suffix;
        }
    }
}
