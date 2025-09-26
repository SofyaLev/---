using System.Linq;
using System;
using System.Collections.Generic;


public class Product
{
    public string Name { get; set; }
    public int Price { get; set; }
    public int Amount { get; set; }

    public Product(string name, int price, int amount)
    {
        Name = name;
        Price = price;
        Amount = amount;
    }
}

class Program 
{
    static List<Product> products = new List<Product>()
    {
        new Product("Вода", 30, 25),
        new Product("Сок яблочный", 40, 15),
        new Product("Twix", 90, 22),
        new Product("Snickers", 100, 10),
        new Product("Печенье шоколадное", 55, 13),
        new Product("Чипсы Lays", 72, 11),
        new Product("Зеленый чай Lipton", 60, 8),
        new Product("Протеиновый батончик", 37, 15)
    };

    static List<int> depositedMoney = new List<int>();
    static int machineBalance = 0;
    static int userBalance = 0;

    static void Main(string[] args)
    {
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
                    ShowProducts();
                    break;
                case "2":
                    DepositeMoney();
                    break;
                case "3":
                    BuyProduct();
                    break;
                case "4":
                    ReturnMoney();
                    break;
                case "5":
                    AdminMode();
                    break;
                case "6":
                    return;
                default:
                Console.WriteLine("Пожалуйста, сделайте другой выбор");
                break;
            }
        }
    }

    static void ShowProducts()
    {
        if (products.Count == 0)
        {
            Console.WriteLine("\nТовары отсутствуют.");
            return;
        }

        Console.WriteLine("\nДоступные товары:");
        for (int i = 0; i < products.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {products[i].Name} -- {products[i].Price} p. Доступное количество: {products[i].Amount} шт.");
        }
    }

    static void DepositeMoney()
    {
        Console.WriteLine("Для оплаты вы можете использовать монеты номиналом 1, 2, 5, 10 рублей, а также купюры по 50, 100 и 200 рублей.");
        Console.Write("Внесите деньги (для завершения введите 0): ");

        string input = Console.ReadLine();
        string[] allowedMoney = {"1", "2", "5", "10", "50", "100", "200", "0"};
        
        if (allowedMoney.Contains(input))
        {
            int money = int.Parse(input);
            depositedMoney.Add(money);
            userBalance += money;
            Console.WriteLine($"Вы внесли {money} рублей. Ваш текущий баланс: {userBalance}");
        }

        else
        {
            Console.WriteLine("Пожалуйста, внесите монеты или купюры доступного номинала!");
        }
    }

    static void BuyProduct()
    {
        if (userBalance == 0)
        {
            Console.WriteLine("Для покупки товара необходимо сначала внести деньги!");
            return;
        }

        if (products.Count == 0) 
        {
            Console.WriteLine("Нет доступных для покупки товаров!");
            return;
        }

        ShowProducts();
        Console.WriteLine("Введите номер выбранного товара (введите 0 для отмены): ");

        string input = Console.ReadLine();

        if (int.TryParse(input, out int choice))
        {
            if (choice == 0) 
            {
                return;
            }

            if (0 < choice && choice <= products.Count)
            {
                Product chosen = products[choice - 1];
                
                if (chosen.Amount == 0)
                {
                    Console.WriteLine("К сожалению, данный товар закончился. Выберите что-нибудь другое!");
                    return;
                }

                if (userBalance >= chosen.Price)
                {
                    Console.WriteLine($"Вы приобрели {chosen.Name}.");
                    chosen.Amount--;
                    machineBalance += chosen.Price;
                    userBalance -= chosen.Price;
                
                    if (userBalance > 0)
                    {
                        Console.WriteLine($"Ваша сдача: {userBalance} рублей.");
                        userBalance = 0;
                    }

                    depositedMoney.Clear();
                }

                else
                {
                    Console.WriteLine("Недостаточно средств!");
                }
            }

            else
            {
                Console.WriteLine("Товара с таким номером нет. Выберите товар из предложенного списка!");
            }
        }

        else
        {
            Console.WriteLine("Ошибка ввода. Введите корректный номер!");
        }
    }

    static void ReturnMoney()
    {
        if (depositedMoney.Count == 0)
        {
            Console.WriteLine("Нет средств для возврата!");
            return;
        }

        Console.WriteLine($"Возвращено {userBalance} рублей.");
        userBalance = 0;
        depositedMoney.Clear();
    }

    static void AdminMode()
    {
        Console.Write("Введите пароль администратора (12345): ");
        string password = Console.ReadLine();
        
        if (password != "12345")
        {
            Console.WriteLine("Неверный пароль!");
            return;
        }

        Console.WriteLine("Вы перешли в режим администратора. Доступные действия: ");
        
        while (true)
        {
            Console.WriteLine("1. Пополнить ассортимент товаров");
            Console.WriteLine("2. Собрать полученные средства");
            Console.WriteLine("3. Вернуться в главное меню");
            Console.Write("Выберите операцию: ");

            string operation = Console.ReadLine();

            switch (operation)
            {
                case "1":
                    RestockProducts();
                    break;
                case "2":
                    Console.WriteLine($"Получено {machineBalance} рублей.");
                    machineBalance = 0;
                    break;
                case "3":
                    return;
                default:
                Console.WriteLine("Пожалуйста, сделайте другой выбор");
                break;
            }
        }
    }

    static void RestockProducts()
    {
        if (products.Count > 0)
        {
            Console.WriteLine("\nСписок имеющихся товаров:");
            ShowProducts();
        }
        
        else
        {
            Console.WriteLine("Товаров пока нет.");
        }

        Console.WriteLine("\nЧто вы хотите сделать?");
        Console.WriteLine("1. Пополнить уже имеющийся товар");
        Console.WriteLine("2. Добавить новый товар");
        Console.Write("Выберите операцию (введите 0 для отмены): ");

        string input = Console.ReadLine();

        if (int.TryParse(input, out int operation))
        {
            if (operation == 0)
            {
                return;
            }

            if (operation == 1)
            {
                Console.Write("Введите номер товара, который хотите пополнить: ");
                
                if (int.TryParse(Console.ReadLine(), out int productNumber))
                {
                    if (0 < productNumber && productNumber <= products.Count)
                    {
                        Console.Write($"Введите количество товара '{products[productNumber - 1].Name}', которое хотите добавить: ");
                        int amount = int.Parse(Console.ReadLine());

                        if (amount > 0)
                        {
                            products[productNumber - 1].Amount += amount;
                            Console.WriteLine($"Вы успешно пополнили товар. Новое количество: {products[productNumber - 1].Amount}.");
                        }

                        else
                        {
                            Console.WriteLine("Вы не можете забрать товар. Пожалуйста, введите положительное число!");
                        }
                    }

                    else
                    {
                        Console.WriteLine("Товара с таким номером нет. Пожалуйста, введите корректный номер!");
                    }
                }

                else
                {
                    Console.WriteLine("Ошибка ввода. Номер товара должен быть числом.");
                }
            }

            else if (operation == 2)
            {
                Console.Write("Введите название нового товара: ");

                string newName = Console.ReadLine();

                if (newName == "")
                {
                    Console.WriteLine("Название не может быть пустым.");
                    return;
                }

                if (products.Any(product => product.Name.ToLower() == newName.ToLower()))
                {
                    Console.WriteLine("Товар с таким названием уже есть. Пожалуйста, перейдите в меню для выбора соответствующей операции.");
                    return;
                }

                Console.Write($"Введите цену нового товара (в рублях): ");
                
                if (int.TryParse(Console.ReadLine(), out int price))
                {

                    if (price <= 0)
                    {
                        Console.WriteLine("Цена не может быть отрицательной или быть равной нулю. Введите положительное число.");
                        return;
                    }
                }

                else
                {
                    Console.WriteLine("Ошибка ввода. Цена товара должна быть числом.");
                }

                Console.Write($"Введите количество товара, которое хотите добавить: ");
                
                if (int.TryParse(Console.ReadLine(), out int amount))
                {
                    if (amount < 0)
                    {
                        Console.WriteLine("Количество товара должно быть положительным числом.");
                    }
                }

                else
                {
                    Console.WriteLine("Ошибка ввода. Количество товара должно быть числом.");
                }

                products.Add(new Product(newName, price, amount));
                Console.WriteLine($"Вы успешно добавили товар '{newName}'!");
            }
            
            else
            {
                Console.WriteLine("Неверный выбор операции.");
            }
        }

        else
        {
            Console.WriteLine("Ошибка ввода. Пожалуйста, введите номер операции, которую хотите совершить.");
        }
    } 
}
