using System.Data;

namespace lab_0;

class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }

    public Product(int id, string name, decimal price, int quantity)
    {
        Id = id;
        Name = name;
        Price = price;
        Quantity = quantity;
    }
}

class VendingMachine
{
    public List<Product> products = new List<Product>();

    public decimal CurrentBalance { get; private set; } = 0;
    public decimal VendingBalance { get; private set; } = 0;

    public void AddProduct(Product product)
    {
        products.Add(product);
        Console.WriteLine($"Товар {product.Name} добавлен\n");
    }

    public void ListProducts()
    {
        Console.WriteLine("Доступные товары:\n");
        foreach (var product in products)
        {
            Console.WriteLine($"{product.Id}. {product.Name} - {product.Price} рублей. Количество: {product.Quantity}");
        }
    }

    public bool PurchaseProduct(int productId, ref decimal currentBalance, ref decimal vendingBalance)
    {
        var product = products. FirstOrDefault(p => p.Id == productId);
        if (product == null)
        {
            Console.WriteLine("Товар не найден");
            return false;
        }
        if (product.Quantity <= 0)
        {
            Console.WriteLine("Товар закончился");
            return false;
        }
        if (currentBalance < product.Price)
        {
            Console.WriteLine("Недостаточно средств");
            return false;
        }

        product.Quantity --;
        currentBalance -= product.Price;
        vendingBalance += product.Price;
        Console.WriteLine($"Можете забрать {product.Name}. Спасибо за покупку!");
        return true;
    }

    public bool InsertCoins(decimal amount, ref decimal currentBalance)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Введите корректную сумму");
            return false;
        }
        currentBalance += amount;
        Console.WriteLine($"Ваш текущий баланс: {currentBalance} рублей");
        return true;
    }

    public bool WithdrawFunds(ref decimal vendingBalance)
    {
        if (vendingBalance <= 0)
        {
            Console.WriteLine("Нет средств для вывода");
            return false;
        }
        Console.WriteLine($"Вывод средств: {vendingBalance}");
        vendingBalance = 0;
        return true;
    }
}

class Programm
{
    static void Main(string[] args)
    {
        VendingMachine vendingMachine = new VendingMachine();
        decimal currentBalance = 0;
        decimal vendingBalance = 0;

        vendingMachine.AddProduct(new Product(1, "KitKat", 120, 10));
        vendingMachine.AddProduct(new Product(2, "Red Bull", 130, 8));
        vendingMachine.AddProduct(new Product(3, "Pringles", 200, 5));
        vendingMachine.AddProduct(new Product(4, "Coca-Cola", 50, 10));

        while (true)
        {
            Console.WriteLine("======================");
            Console.WriteLine($"|SOTA Vending Machine|");
            Console.WriteLine("======================");
            Console.WriteLine("We really ARE the best");
            Console.WriteLine("Меню:");
            Console.WriteLine("1. Показать товары");
            Console.WriteLine("2. Внести монеты");
            Console.WriteLine("3. Приобрести товар");
            Console.WriteLine("4. Режим администратора");
            Console.WriteLine("5. Показать текущий баланс");
            Console.WriteLine("6. Получить сдачу");
            Console.WriteLine("0. Выйти");

            Console.Write("Выберите действие: ");
            var choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    vendingMachine.ListProducts();
                    break;
                case "2":
                    Console.Write("Введите номинал монеты (1, 2, 5, 10 рублей): ");
                    if (int.TryParse(Console.ReadLine(), out int coinValue) && (coinValue == 1 || coinValue == 2 || coinValue == 5 || coinValue == 10))
                    {
                        Console.Write("Введите количество монет: ");
                        if (int.TryParse(Console.ReadLine(), out int coinCount) && coinCount > 0)
                        {
                            vendingMachine.InsertCoins(coinValue * coinCount, ref currentBalance);
                        }
                        else
                        {
                            Console.WriteLine("Некорректное количество монет");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Некорректный номинал монеты");
                    }
                    break;
                case "3":
                    Console.Write("Введите ID товара для покупки: ");
                    if (int.TryParse(Console.ReadLine(), out int productId))
                    {
                        vendingMachine.PurchaseProduct(productId, ref currentBalance, ref vendingBalance);
                    }
                    else
                    {
                        Console.WriteLine("Некорректный ID.");
                    }
                    break;
                case "4":
                    Console.Write("Введите пароль админитстратора: ");
                    string correctPassword = "thebestadmin678";
                    string? password = Console.ReadLine();
                    if (password == correctPassword)
                    {
                        while (true)
                        {
                            Console.WriteLine("Режим администратора:");
                            Console.WriteLine("1. Добавить товар");
                            Console.WriteLine("2. Вывести средства");
                            Console.WriteLine("0. Назад");

                            Console.Write("Ваш выбор операции: ");
                            string? adminChoice = Console.ReadLine();
                            if (adminChoice == "1")
                            {
                                Console.Write("Введите ID товара: ");
                                int id = int.Parse(Console.ReadLine());
                                var existingProduct = vendingMachine.products.FirstOrDefault(p => p.Id == id);
                                if (existingProduct != null)
                                {
                                    Console.Write($"Товар c таким ID уже существует: {existingProduct.Name}. Введите новое навзание товара: ");
                                    existingProduct.Name = Console.ReadLine();

                                    Console.Write("Введите новую цену товара: ");
                                    existingProduct.Price = decimal.Parse(Console.ReadLine());

                                    Console.Write("Введите новое количество товара: ");
                                    existingProduct.Quantity = int.Parse(Console.ReadLine());
                                }
                                else
                                {
                                    Console.Write("Введите название товара: ");
                                    string name = Console.ReadLine();

                                    Console.Write("Введите цену товара: ");
                                    decimal price = decimal.Parse(Console.ReadLine());

                                    Console.Write("Введите количество товара: ");
                                    int quantity = int.Parse(Console.ReadLine());

                                    vendingMachine.AddProduct(new Product(id, name, price, quantity));
                                }
                            }
                            else if (adminChoice == "2")
                            {
                                Console.WriteLine($"Текущий баланс автомата: {vendingBalance}");
                                Console.Write("Вывести все средства? (y/n): ");
                                var confirm = Console.ReadLine();
                                if (confirm.ToLower() == "y")
                                {
                                    vendingMachine.WithdrawFunds(ref vendingBalance);
                                }
                            }
                            else if (adminChoice == "0")
                            {
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Некорректный выбор команды. Введите команду заново: ");
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Неверный пароль.");
                    }
                    break;
                case "5":
                    Console.WriteLine($"Текущий баланс: {currentBalance} рублей.");
                    break;
                case "6":
                    if (currentBalance > 0)
                    {
                        Console.WriteLine($"Вы получили сдачу: {currentBalance} рублей.");
                        currentBalance = 0;
                    }
                    else
                    {
                        Console.WriteLine("Сдачи нет");
                    }
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Некорректный выбор");
                    break;
            }
        }
    }
}