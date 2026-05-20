using System.Runtime.InteropServices;
using System.Transactions;

namespace BankingApplication
{
    internal class Program
    {

        static void Main(string[] args)
        {
            //Console.WriteLine("Bank Of Ceylon");

            //Console.WriteLine("=====================");
            //Console.WriteLine("Welcome to our Bank");
            //Console.WriteLine("=====================");

            //string bankname = "Bank Of Ceylon";
            //string holderName = "Shayi";
            //int accountNumber = 23456789;
            //decimal accountBalance = 10000.367m;

            //Console.WriteLine("Bank Name : " + bankname);

            //Console.WriteLine("Account Holder : " + holderName);

            //Console.WriteLine("Account Number : " + accountNumber);

            //Console.WriteLine("Current Balance : " + accountBalance);

            //Console.WriteLine("Account Holder : " + holderName + " , Account Number : " + accountNumber + " , Current Balance : " + accountBalance);

            //Console.WriteLine("Current Balance : " + accountBalance.ToString("F2"));

            //Console.Clear();



            //Console.Write("Enter Your Name : ");
            //string name = Console.ReadLine();

            //Console.WriteLine("Hello " + name + " Welcome!");

            //Console.Write("Enter your opening balance :");

            //decimal openingBalance = decimal.Parse(Console.ReadLine());


            //Console.WriteLine("====BANK MENU====");

            //Console.WriteLine("1.View Account");
            //Console.WriteLine("2.Check Balance");
            //Console.WriteLine("3.Deposit");
            //Console.WriteLine("4.Withdraw");
            //Console.WriteLine("5.Exit");


            //int option = 1;
            //while (option != 5)
            //{
            //    Console.Write("Choose a menu option: ");
            //    option = int.Parse(Console.ReadLine());

            //    {
            //        if (option == 1)
            //        {
            //            Console.WriteLine("Account Holder : " + holderName);
            //            Console.WriteLine("Account Number : " + accountNumber);
            //        }
            //        else if (option == 2)
            //        {
            //            Console.WriteLine("Current Balance : " + accountBalance);
            //        }
            //        else if (option == 3)
            //        {
            //            Console.Write("Enter amount to deposit: ");
            //            int deposit = int.Parse(Console.ReadLine());

            //            if (deposit > 0)
            //            {
            //                accountBalance += deposit;
            //                Console.WriteLine("Current Balance : " + accountBalance);
            //                Console.WriteLine("Amount deposited sucessfully!");
            //            }
            //            else
            //            {
            //                Console.WriteLine("Insufficiant Balance!");
            //            }
            //        }
            //        else if (option == 4)
            //        {
            //            Console.Write("Enter amount to withdraw: ");
            //            int withdraw = int.Parse(Console.ReadLine());

            //            if (withdraw > 0)
            //            {
            //                if (withdraw < accountBalance)
            //                {
            //                    accountBalance -= withdraw;
            //                    Console.WriteLine("Current Balance : " + accountBalance);
            //                    Console.WriteLine("Amount withdrawn sucessfully!");
            //                }
            //                else
            //                {
            //                    Console.WriteLine("Insufficiant Balance!");

            //                }
            //            }
            //            else
            //            {
            //                Console.WriteLine("Insufficiant Balance!");
            //            }

            //        }
            //        else if (option == 5)
            //        {
            //            Console.WriteLine("Thankyou for using our banking app!");
            //        }
            //        else
            //        {
            //            Console.WriteLine("Invalid option! Try again");
            //        }
            //    }
            //}




            //switch (option)
            //{
            //    case 1:
            //        Console.WriteLine("Account Holder : " + holderName);
            //        Console.WriteLine("Account Number : " + accountNumber);
            //        break;

            //    case 2:
            //        Console.WriteLine("Current Balance : " + accountBalance);
            //        break;

            //    case 3:
            //        Console.Write("Enter amount to deposit: ");
            //        int deposit = int.Parse(Console.ReadLine());
            //        accountBalance += deposit;
            //        Console.WriteLine("Current Balance : " + accountBalance);
            //        Console.WriteLine("Amount deposited sucessfully!");
            //        break;

            //    case 4:
            //        Console.Write("Enter amount to withdraw: ");
            //        int withdraw = int.Parse(Console.ReadLine());
            //        accountBalance -= withdraw;
            //        Console.WriteLine("Current Balance : " + accountBalance);
            //        Console.WriteLine("Amount withdrawn sucessfully!");
            //        break;

            //    case 5:
            //        Console.WriteLine("Thankyou for using our banking app!");
            //        break;

            //    default:
            //        Console.WriteLine("Invalid option! Try again");
            //        break;
            //}


            //Console.ReadKey();

            //Console.Clear();

            WelcomeMessage();
            ShowMenu();
            AccountDetails("Shanu", 234567);
            deposit();
            withdraw();

            static void WelcomeMessage()
            {
                Console.WriteLine("Welcome to our banking system!");

            }


            static void ShowMenu()
            {
                Console.WriteLine("====BANK MENU====");

                Console.WriteLine("1.View Account");
                Console.WriteLine("2.Check Balance");
                Console.WriteLine("3.Deposit");
                Console.WriteLine("4.Withdraw");
                Console.WriteLine("5.Exit");
            }

            static void AccountDetails(string holderName, int accountNumber)
            {
                Console.WriteLine("Account Holder : " + holderName);

                Console.WriteLine("Account Number : " + accountNumber);
            }

            static decimal deposit()
            {
                decimal accountBalance = 10000.367m;
                Console.WriteLine("Current Balance : " + accountBalance);

                Console.Write("Enter amount to deposit: ");
                decimal deposit = decimal.Parse(Console.ReadLine());

                if (deposit > 0)
                {
                    accountBalance += deposit;
                    Console.WriteLine("New Balance : " + accountBalance);
                    Console.WriteLine("Amount deposited sucessfully!");
                }
                else
                {
                    Console.WriteLine("Insufficiant Balance!");
                }
                return accountBalance;
            }

            static decimal withdraw()
            {
                decimal accountBalance = 10000.367m;
                Console.WriteLine("Current Balance : " + accountBalance);

                Console.Write("Enter amount to withdraw: ");
                decimal withdraw = decimal.Parse(Console.ReadLine());

                if (withdraw > 0)
                {
                    if (withdraw < accountBalance)
                    {
                        accountBalance -= withdraw;
                        Console.WriteLine("New Balance : " + accountBalance);
                        Console.WriteLine("Amount withdrawn sucessfully!");
                    }
                    else
                    {
                        Console.WriteLine("Insufficiant Balance!");

                    }
                }
                return accountBalance;
            }

            BankAccount account1 = new BankAccount();

            account1.accountHolder = "Shanu";
            account1.accountNumber = 1234567;
            account1.balance = 50000.125m;

            Console.WriteLine("Account Holder : " + account1.accountHolder);
            Console.WriteLine("Account Number : " + account1.accountNumber);
            Console.WriteLine("Balance : " + account1.balance);

            Console.ReadKey();
        }
    } 
    class BankAccount
    {
        public string accountHolder;
        public int accountNumber;
        public decimal balance;

    }
 }


