
namespace вариант4
{
    struct Product
    {
        public string Name;
        public int Quantity;
        public double Price;
        public string Manufacturer;
        public DateTime ArrivalDate;
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.Write("Введите количество товаров: ");
            int n = int.Parse(Console.ReadLine());

            Product[] products = new Product[n];

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\n--- Товар {i + 1} ---");
                Console.Write("Наименование: ");
                products[i].Name = Console.ReadLine();

                Console.Write("Количество: ");
                products[i].Quantity = int.Parse(Console.ReadLine());

                Console.Write("Цена: ");
                products[i].Price = double.Parse(Console.ReadLine());

                Console.Write("Изготовитель: ");
                products[i].Manufacturer = Console.ReadLine();

                Console.Write("Дата поступления на склад (дд.мм.гггг): ");
                products[i].ArrivalDate = DateTime.Parse(Console.ReadLine());
            }

            int count = 0;
            for (int i = 0; i < n; i++)
            {
                if (products[i].Quantity > 5)
                    count++;
            }

            Console.WriteLine($"\n========================================");
            Console.WriteLine($"Количество товаров с кол-вом > 5: {count}");
            Console.WriteLine("========================================");

            if (count > 0)
            {
                Console.WriteLine("\nСведения о товарах:");
                Console.WriteLine("------------------------------------------------------------");
                Console.WriteLine($"{"Наименование",-15} {"Кол-во",6} {"Цена",8} {"Изготовитель",-15} {"Дата пост.",12}");
                Console.WriteLine("------------------------------------------------------------");

                for (int i = 0; i < n; i++)
                {
                    if (products[i].Quantity > 5)
                    {
                        Console.WriteLine($"{products[i].Name,-15} {products[i].Quantity,6} {products[i].Price,8:F2} {products[i].Manufacturer,-15} {products[i].ArrivalDate:dd.MM.yyyy}");
                    }
                }
            }
            else
            {
                Console.WriteLine("Товаров с количеством больше 5 не найдено.");
            }

            Console.ReadKey();
        }
    }
}