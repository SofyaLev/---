using System;
using VendingMachineLab.Services;

class Program
{
    static void Main(string[] args)
    {
        VendingMachineService vendingMachine = new VendingMachineService();

        Console.WriteLine("Приветствуем вас в вендинговом автомате! Вы можете выбрать, какое действие хотите совершить. Для этого введите номер нужной операции из данного списка:");

        while (true)
        {
            Console.WriteLine("1. Посмотреть список доступных товаров");
            Console.WriteLine("2. Внести деньги");
            Console.WriteLine("3. Купить товар");
            Console.WriteLine("4. Отменить операцию и вернуть деньги");
            Console.WriteLine("5. Перейти в режим администратора");
            Console.WriteLine("6. Выйти");
            Console.Write("Выберите операцию: ");

            string operation = Console.ReadLine();

            switch (operation)
            {
                case "1":
                    vendingMachine.ShowProducts();
                    break;
                case "2":
                    vendingMachine.DepositeMoney();
                    break;
                case "3":
                    vendingMachine.BuyProduct();
                    break;
                case "4":
                    vendingMachine.ReturnMoney();
                    break;
                case "5":
                    vendingMachine.AdminMode();
                    break;
                case "6":
                    return;
                default:
                    Console.WriteLine("Пожалуйста, сделайте другой выбор");
                    break;
            }
        }
    }
}