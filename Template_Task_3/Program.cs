using Template_Task_3.DemoClasses;
using Template_Task_3.Helpers;
using Template_Task_3.StackAndHeap;

namespace Template_Task_3;

internal class Program
{
    static Dictionary<string, Product> products = new Dictionary<string, Product>();
    static List<string> logMessages = new List<string>();
    static Queue<Customer> customerQueue = new Queue<Customer>();
    static Stack<Sale> saleHistory = new Stack<Sale>();

    static string ReadLine => Console.ReadLine() ?? string.Empty;

    static void Main(string[] args)
    {
        SeedProducts();

        bool running = true;

        do
        {
            PrintMenu();

            Console.Write("Välj: ");
            string choice = ReadLine;

            Console.WriteLine();

            switch (choice)
            {
                case MenuConstants.ShowProducts:
                    PrintProducts();
                    break;

                case MenuConstants.FindProduct:
                    FindProduct();
                    break;

                case MenuConstants.AddProduct:
                    AddProduct();
                    break;

                case MenuConstants.ChangeStock:
                    ChangeStock();
                    break;

                case MenuConstants.GetBetterPrice:
                    ShowBetterPrice();
                    break;

                case MenuConstants.AddCustomerToQueue:
                    AddCustomerToQueue();
                    break;

                case MenuConstants.ServeNextCustomer:
                    ServeNextCustomer();
                    break;

                case MenuConstants.PrintCustomerQueue:
                    PrintCustomerQueue();
                    break;

                case MenuConstants.SellProduct:
                    SellProduct();
                    break;

                case MenuConstants.UndoLastSale:
                    UndoLastSale();
                    break;

                case MenuConstants.PrintLog:
                    PrintLog();
                    break;

                case MenuConstants.ArrayLab:
                    ArrayLab();
                    break;

                case MenuConstants.ListLab:
                    ListLab();
                    break;

                case MenuConstants.ReverseTextLab:
                    ReverseTextLab();
                    break;

                case MenuConstants.WordCountLab:
                    WordCountLab();
                    break;

                case MenuConstants.ParenthesesLab:
                    ParenthesesLab();
                    break;

                case MenuConstants.MemoryLab:
                    MemoryLab();
                    break;

                case MenuConstants.RecursionLab:
                    RecursionLab();
                    break;

                case MenuConstants.SaveLogToFile:
                    SaveLogToFile();
                    break;

                case MenuConstants.Exit:
                    running = false;
                    break;

                default:
                    Console.WriteLine("Felaktigt val.");
                    break;
            }

            if (running)
            {
                Console.WriteLine();
                Console.WriteLine("Tryck på valfri tangent för att fortsätta...");
                Console.ReadKey();
                Console.Clear();
            }
        }
        while (running);
    }

    static void PrintMenu()
    {
        Console.WriteLine(MenuConstants.Title);
        Console.WriteLine();

        foreach (MenuItem item in MenuConstants.Items)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine();
    }

    // Gemensam metod för att läsa produktkoder.
    static string ReadProductCode()
    {
        Console.Write("Ange produktkod: ");
        return ReadLine.Trim().ToUpper();
    }

    // Används av sökning, lagerändring och försäljning.
    static Product? ReadProduct()
    {
        string code = ReadProductCode();

        if (products.TryGetValue(code, out Product? product))
        {
            return product;
        }

        Console.WriteLine("Produkten hittades inte.");
        return null;
    }

    static void ShowBetterPrice()
    {
        string code = ReadProductCode();
        decimal price = GetPriceBetter(code);

        if (price == -1)
        {
            Console.WriteLine("Produkten hittades inte.");
        }
        else
        {
            Console.WriteLine($"Pris: {price} kr");
        }
    }

    #region Dictionary

    static void SeedProducts()
    {
        products["KAF"] = new Product("KAF", "Kaffe", 15m, 50);
        products["TE"] = new Product("TE", "Te", 12m, 30);
        products["BUL"] = new Product("BUL", "Bulle", 18m, 20);
        products["MCK"] = new Product("MCK", "Macka", 35m, 15);
        products["MJÖ"] = new Product("MJÖ", "Mjölk", 17m, 25);
        products["BRÖ"] = new Product("BRÖ", "Bröd", 25m, 20);
        products["OST"] = new Product("OST", "Ost", 45m, 12);
        products["ÄPP"] = new Product("ÄPP", "Äpple", 5m, 40);
        products["BAN"] = new Product("BAN", "Banan", 6m, 35);
        products["JUI"] = new Product("JUI", "Juice", 22m, 18);
    }

    static void PrintProducts()
    {
        Console.WriteLine("=== Produkter ===");

        decimal totalValue = 0;

        foreach (Product product in products.Values)
        {
            Console.WriteLine(product);
            totalValue += product.Price * product.Stock;
        }

        Console.WriteLine($"Totalt lagervärde: {totalValue} kr");

        // Dictionary passar eftersom varje produkt har en unik kod
        // som kan användas för att hitta produkten snabbt.
    }

    static void FindProduct()
    {
        Product? product = ReadProduct();

        if (product != null)
        {
            Console.WriteLine(product);
        }

        // TryGetValue returnerar false om nyckeln saknas
        // istället för att ge ett fel.
    }

    static void AddProduct()
    {
        string code = ReadProductCode();

        if (code == "" || products.ContainsKey(code))
        {
            Console.WriteLine("Ogiltig produktkod eller koden finns redan.");
            return;
        }

        Console.Write("Ange produktnamn: ");
        string name = ReadLine;

        if (name == "")
        {
            Console.WriteLine("Produktnamnet får inte vara tomt.");
            return;
        }

        decimal price = InputHelpers.ReadDecimal("Ange pris: ");
        int stock = InputHelpers.ReadInt("Ange lagersaldo: ");

        if (price < 0 || stock < 0)
        {
            Console.WriteLine("Pris och lagersaldo får inte vara negativa.");
            return;
        }

        Product product = new Product(code, name, price, stock);
        products.Add(code, product);

        logMessages.Add($"Produkt tillagd: {name}");
        Console.WriteLine("Produkten har lagts till.");

        // Nyckeln är produktkoden och värdet är Product-objektet.
    }

    static void ChangeStock()
    {
        Product? product = ReadProduct();

        if (product == null)
        {
            return;
        }

        int stock = InputHelpers.ReadInt("Ange nytt lagersaldo: ");

        if (stock < 0)
        {
            Console.WriteLine("Lagersaldot får inte vara negativt.");
            return;
        }

        product.Stock = stock;

        logMessages.Add($"Lagersaldo ändrat för {product.Code} till {stock}");
        Console.WriteLine("Lagersaldot har ändrats.");
    }

    static decimal GetPriceBad(string code)
    {
        if (code == "KAF")
        {
            return 15;
        }
        else if (code == "TE")
        {
            return 12;
        }
        else if (code == "BUL")
        {
            return 18;
        }
        else if (code == "MCK")
        {
            return 35;
        }
        else
        {
            return -1;
        }
    }

    static decimal GetPriceBetter(string code)
    {
        Dictionary<string, decimal> prices = new Dictionary<string, decimal>();

        prices["KAF"] = 15m;
        prices["TE"] = 12m;
        prices["BUL"] = 18m;
        prices["MCK"] = 35m;

        // Med Dictionary behöver jag bara lägga till en ny nyckel
        // och ett pris istället för en ny if/else-sats.

        if (prices.TryGetValue(code, out decimal price))
        {
            return price;
        }

        return -1;
    }

    #endregion

    #region Queue

    static void AddCustomerToQueue()
    {
        string name = InputHelpers.ReadString("Ange kundens namn: ");

        Customer customer = new Customer(name);

        customerQueue.Enqueue(customer);

        Console.WriteLine($"{name} har plats {customerQueue.Count} i kön.");

        logMessages.Add($"Kund tillagd i kön: {name}");

        // FIFO betyder First In, First Out.
        // Den som kommer först går först.
    }

    static void ServeNextCustomer()
    {
        if (customerQueue.Count == 0)
        {
            Console.WriteLine("Kundkön är tom.");
            return;
        }

        Customer customer = customerQueue.Dequeue();

        Console.WriteLine($"{customer.Name} blev betjänad.");

        logMessages.Add($"Kund betjänad: {customer.Name}");

        // Queue passar eftersom kunden som kom först
        // också ska bli betjänad först.
    }

    static void PrintCustomerQueue()
    {
        Console.WriteLine("=== Kundkö ===");

        if (customerQueue.Count == 0)
        {
            Console.WriteLine("Kundkön är tom.");
            return;
        }

        int position = 1;

        foreach (Customer customer in customerQueue)
        {
            Console.WriteLine($"{position}. {customer}");
            position++;
        }
    }

    #endregion

    #region Stack

    static void SellProduct()
    {
        if (customerQueue.Count == 0)
        {
            Console.WriteLine("Kundkön är tom.");
            return;
        }

        Customer customer = customerQueue.Peek();

        Product? product = ReadProduct();

        if (product == null)
        {
            return;
        }

        if (product.Stock == 0)
        {
            Console.WriteLine("Produkten är slut i lager.");
            return;
        }

        product.Stock--;

        Sale sale = new Sale(
            product.Code,
            product.Name,
            product.Price,
            customer.Name
        );

        saleHistory.Push(sale);

        logMessages.Add($"Försäljning: {sale}");

        Console.WriteLine(sale);

        // Kunden stannar i kön för att kunna köpa flera produkter.
        // Stack passar eftersom senaste försäljningen ångras först.
    }

    static void UndoLastSale()
    {
        if (saleHistory.Count == 0)
        {
            Console.WriteLine("Det finns ingen försäljning att ångra.");
            return;
        }

        Sale sale = saleHistory.Pop();

        Product product = products[sale.ProductCode];

        product.Stock++;

        logMessages.Add($"Ångrad försäljning: {sale}");

        Console.WriteLine($"Försäljningen ångrades: {sale}");

        // LIFO betyder Last In, First Out.
        // Det senaste som lades till tas ut först.
    }

    static void ReverseTextLab()
    {
        Console.WriteLine("=== Stack-labb: vänd text ===");
        Console.Write("Skriv en text: ");

        string text = ReadLine;

        Stack<char> letters = new Stack<char>();

        foreach (char letter in text)
        {
            letters.Push(letter);
        }

        while (letters.Count > 0)
        {
            Console.Write(letters.Pop());
        }

        Console.WriteLine();
    }

    #endregion

    #region List

    static void PrintLog()
    {
        Console.WriteLine("=== Logg ===");

        if (logMessages.Count == 0)
        {
            Console.WriteLine("Inga loggmeddelanden finns.");
            return;
        }

        foreach (string message in logMessages)
        {
            Console.WriteLine(message);
        }

        // List passar eftersom loggen kan växa
        // och behåller ordningen på meddelandena.
    }

    static void ListLab()
    {
        Console.WriteLine("=== List-labb ===");

        List<string> shoppingList = new List<string>();

        PrintListInfo(shoppingList, "Start");

        shoppingList.Add("Mjölk");
        PrintListInfo(shoppingList, "Efter Mjölk");

        shoppingList.Add("Bröd");
        PrintListInfo(shoppingList, "Efter Bröd");

        shoppingList.Add("Smör");
        PrintListInfo(shoppingList, "Efter Smör");

        shoppingList.Add("Ost");
        PrintListInfo(shoppingList, "Efter Ost");

        shoppingList.Add("Yoghurt");
        PrintListInfo(shoppingList, "Efter Yoghurt");

        shoppingList.Remove("Smör");
        PrintListInfo(shoppingList, "Efter Remove");

        string[] newItems = { "Ägg", "Ris", "Pasta", "Bananer" };

        foreach (string item in newItems)
        {
            shoppingList.Add(item);
            PrintListInfo(shoppingList, $"Efter {item}");
        }

        Console.WriteLine("Hela inköpslistan:");

        foreach (string item in shoppingList)
        {
            Console.WriteLine(item);
        }

        // 1. Count är antalet element i listan.
        // 2. Capacity är antalet element som får plats innan listan behöver växa.
        // 3. Capacity ökar i större steg för att spara arbete vid nya tillägg.
        // 4. Nej, Capacity minskar inte automatiskt när ett element tas bort.
    }

    static void PrintListInfo(List<string> list, string message)
    {
        Console.WriteLine(
            $"{message}: Count = {list.Count}, Capacity = {list.Capacity}"
        );
    }

    #endregion

    #region Array

    static void ArrayLab()
    {
        Console.WriteLine("=== Array-labb ===");

        string[] weekdays =
        {
            "Måndag",
            "Tisdag",
            "Onsdag",
            "Torsdag",
            "Fredag"
        };

        Console.WriteLine("Med for:");

        for (int i = 0; i < weekdays.Length; i++)
        {
            Console.WriteLine(weekdays[i]);
        }

        Console.WriteLine("Med foreach:");

        foreach (string day in weekdays)
        {
            Console.WriteLine(day);
        }

        // 1. En array passar när antalet element är känt och inte ska ändras.
        // 2. weekdays[5] ger IndexOutOfRangeException eftersom indexen är 0-4.
        // 3. En array har en fast längd som bestäms när den skapas.
    }

    #endregion

    #region Blandat_Stack_Heap_mm

    static void WordCountLab()
    {
        Console.WriteLine("=== Dictionary-labb: räkna ord ===");

        Console.WriteLine("Skriv en mening:");

        string text = ReadLine;

        Dictionary<string, int> wordCounts = CountWords(text);

        Console.WriteLine("Resultat:");

        foreach (KeyValuePair<string, int> pair in wordCounts)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }

        // Dictionary gör att jag snabbt kan hitta ett ord och öka dess antal.
    }

    static Dictionary<string, int> CountWords(string text)
    {
        Dictionary<string, int> wordCounts = new Dictionary<string, int>();

        string[] words = text.Split(
            new char[] { ' ', '.', '!', '?', ':', ';' },
            StringSplitOptions.RemoveEmptyEntries
        );

        foreach (string word in words)
        {
            string lowerWord = word.ToLower();

            if (wordCounts.ContainsKey(lowerWord))
            {
                wordCounts[lowerWord]++;
            }
            else
            {
                wordCounts[lowerWord] = 1;
            }
        }

        // Nyckeln är ordet och värdet är antalet gånger ordet förekommer.

        return wordCounts;
    }

    static void ParenthesesLab()
    {
        Console.WriteLine("=== Kontrollera parenteser ===");

        Console.WriteLine("Skriv en kodrad eller parentessträng:");

        string input = ReadLine;

        bool isCorrect = CheckParentheses(input);

        if (isCorrect)
        {
            Console.WriteLine("Strängen är välformad.");
        }
        else
        {
            Console.WriteLine("Strängen är INTE välformad.");
        }
    }

    static bool CheckParentheses(string text)
    {
        Stack<char> parentheses = new Stack<char>();

        Dictionary<char, char> matching = new Dictionary<char, char>();

        matching[')'] = '(';
        matching[']'] = '[';
        matching['}'] = '{';

        foreach (char character in text)
        {
            if (character == '(' || character == '[' || character == '{')
            {
                parentheses.Push(character);
            }
            else if (matching.TryGetValue(character, out char opening))
            {
                if (parentheses.Count == 0)
                {
                    return false;
                }

                if (parentheses.Pop() != opening)
                {
                    return false;
                }
            }
        }

        // Stack håller reda på den senaste öppnande parentesen.
        // Dictionary hittar rätt öppnare utan många if/else-satser.

        return parentheses.Count == 0;
    }

    static void MemoryLab()
    {
        Console.WriteLine("=== Value type: int ===");

        int number1 = 10;
        int number2 = number1;

        number2 = 99;

        Console.WriteLine($"number1: {number1}");
        Console.WriteLine($"number2: {number2}");

        Console.WriteLine();
        Console.WriteLine("=== Value type: struct ===");

        ScoreValue score1 = new ScoreValue(10);
        ScoreValue score2 = score1;

        score2.Points = 99;

        Console.WriteLine($"score1.Points: {score1.Points}");
        Console.WriteLine($"score2.Points: {score2.Points}");

        Console.WriteLine();
        Console.WriteLine("=== Reference type: class ===");

        ScoreReference refScore1 = new ScoreReference(10);
        ScoreReference refScore2 = refScore1;

        refScore2.Points = 99;

        Console.WriteLine($"refScore1.Points: {refScore1.Points}");
        Console.WriteLine($"refScore2.Points: {refScore2.Points}");

        Console.WriteLine();
        Console.WriteLine("=== Reference type: Product ===");

        Product product1 = new Product("KAF", "Kaffe", 15, 20);
        Product product2 = product1;

        product2.Stock = 0;

        Console.WriteLine(product1);
        Console.WriteLine(product2);

        // 1. int är en value type. number2 får en egen kopia av värdet.
        // 2. ScoreValue är en struct. score2 får en egen kopia av score1.
        // 3. Product är en class. Båda variablerna pekar på samma objekt.
        // 4. Product är en reference type.
        // 5. Product-objektet och dess fält finns på heapen.
        // 6. Ändringar i objektet syns genom båda variablerna.
        // 7. Minnets stack hanterar metodanrop och lokala data.
        // Stack<T> är en datastruktur som tar ut element i LIFO-ordning.

        // Teorifrågorna i PDF:

        // 1. Stacken hanterar metodanrop. När en metod avslutas tas
        // dess anrop bort. Heapen lagrar objekt. Garbage Collector
        // frigör minne från objekt som inte längre kan nås.

        // 2. Value types innehåller värden som kopieras vid tilldelning.
        // De kan ligga i stacken eller i ett objekt på heapen.
        // Reference types kopierar referensen vid tilldelning,
        // vilket gör att två variabler kan peka på samma objekt.

        // 3. Den första metoden returnerar 3 eftersom värdet kopieras.
        // Den andra returnerar 4 eftersom referenserna pekar på samma objekt.
    }

    #endregion

    #region ExtraUppgifter

    // Extrauppgifterna är frivilliga och inte genomförda.
    static void RecursionLab()
    {
        Console.WriteLine("Rekursion är en extrauppgift som inte är genomförd.");
    }

    static void SaveLogToFile()
    {
        Console.WriteLine("Filhantering är en extrauppgift som inte är genomförd.");
    }

    #endregion
}