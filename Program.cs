using System.Security.Principal;
using System.Text;
using Task14.Models;

namespace Task14;
public class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        bool endTask = false;

        while (!endTask)
        {
            Console.Clear();
            RegisterOrLogin();
            Margin();
            Console.Write("Menuda seçim üçün uyğun rəqəmi daxil edin: ");
            int regOrLoginItem = int.Parse(Console.ReadLine());

            switch (regOrLoginItem)
            {
                case 1:
                    Bank.RegisterAccount();
                    break;
                case 2:
                    var user = Bank.Login();

                    if (user == null)
                    {
                        Console.WriteLine("Login uğursuz oldu!");
                        break;
                    }

                    if (user is Admin admin)
                    {
                        Console.WriteLine("Admin olaraq daxil olundu!");
                        AdminDashboard();
                    }
                    else if (user is Account account)
                    {
                        Console.WriteLine("İstifadəçi olaraq daxil olundu!");
                        AccountOperations(account);
                    }
                    break;
                case 0:
                    endTask = true;
                    break;
                default:
                    Console.WriteLine("Yanlış daxiletmə!!!");
                    break;
            }
            Console.WriteLine("\nDavam etmək üçün Enter bas...");
            Console.ReadLine();
        }

        void RegisterOrLogin(){
            Console.WriteLine("/********** Register || Login **********/");
            Console.WriteLine("1.Qeydiyyatdan keç");
            Console.WriteLine("2.Daxil ol");
            Console.WriteLine("0.Çıxış");
        }
        void AdminDashboard()
        {
            bool exitAdmin = false;

            while (!exitAdmin)
            {
                Console.Clear();
                Console.WriteLine("=== ADMIN PANEL ===");
                Console.WriteLine("1. İstifadəçilərə bax");
                Console.WriteLine("2. İstifadəçi sil");
                Console.WriteLine("0. Çıxış");
                Console.Write("Seçim edin: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Admin.ShowAllAccounts();
                        break;
                    case "2":
                        Console.WriteLine("Silmək istədiyiniz istifadəçinin 'id' daxil edin: ");
                        int userId = int.Parse(Console.ReadLine());
                        Admin.DeleteAccount(userId);
                        break;
                    case "0":
                        exitAdmin = true;
                        break;
                    default:
                        Console.WriteLine("Yanlış seçim!");
                        break;
                }

                Console.WriteLine("\nDavam etmək üçün Enter bas...");
                Console.ReadLine();
                Console.Clear();
            }
        }
        void AccountOperations(Account account)
        {
            bool exitAccount = false;
            while (!exitAccount) {
                Console.WriteLine("/********** Bank əməliyyatları **********/");
                Console.WriteLine("1.Balansı artır");
                Console.WriteLine("2.Pul çıxarma");
                Console.WriteLine("3.Başqa karta pul göndər");
                Console.WriteLine("0.Çıxış");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Əlavə etmək istədiyiniz məbləği daxil edin: ");
                        double amount = double.Parse(Console.ReadLine());
                        account.Deposit(amount);
                        break;
                    case "2":
                        Console.Write("Çıxarmaq istədiyiniz məbləği daxil edin: ");
                        double amountForWithdraw = double.Parse(Console.ReadLine());
                        account.Withdraw(amountForWithdraw);
                        break;
                    case "3":
                        Console.Write("Göndərmək istədiyiniz kart nömrəsi: ");
                        string recieverNumber = Console.ReadLine();
                        Console.Write("Çıxarmaq istədiyiniz məbləği daxil edin: ");
                        double amountForReciever = double.Parse(Console.ReadLine());
                        account.Transfer(account.AccountNumber, recieverNumber, amountForReciever);
                        break;
                    case "0":
                        exitAccount = true;
                        break;
                    default:
                        Console.WriteLine("Yanlış seçim!");
                        break;
                }

                Console.WriteLine("\nDavam etmək üçün Enter bas...");
                Console.ReadLine();
                Console.Clear();
            }
          
        }
        void Margin()
        {
            Console.WriteLine("");
            Console.WriteLine("");
        }
    }
}


