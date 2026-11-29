
bool running = true;

while (running)
{
    Console.WriteLine("============================================================");
    Console.WriteLine("Enter a type of your coin:");
    Console.WriteLine("Dolar, Euro, Real");
    string CoinType = (Console.ReadLine() ?? "").ToLower();
    Console.WriteLine("============================================================");

    switch (CoinType)
    {
        case "dolar":
            Console.WriteLine("============================================================");
            Console.WriteLine("Type which coin you want to convert to:");
            CoinType = (Console.ReadLine() ?? "").ToLower();
            Console.WriteLine("============================================================");

            if (CoinType == "real")
            {
                Console.WriteLine("============================================================");
                Console.WriteLine("Your type is {0}!", CoinType);
                Console.WriteLine("how much do you want to convert?");
                Console.WriteLine("============================================================");
                decimal amount = Convert.ToDecimal(Console.ReadLine());
                Real realCoin = new Real();
                decimal result = realCoin.DolarToReal(amount);

                Console.WriteLine("The value is {0}", result);
                Console.WriteLine("============================================================");
            }
            else if (CoinType == "euro")
            {
                Console.WriteLine("============================================================");
                Console.WriteLine("Your type is {0}!", CoinType);
                Console.WriteLine("how much do you want to convert?");
                decimal amount = Convert.ToDecimal(Console.ReadLine());
                Real realCoin = new Real();
                decimal result = realCoin.DolarToEuro(amount);

                Console.WriteLine("The value is {0}", result);
                Console.WriteLine("============================================================");
            }
            else
            {
                Console.WriteLine("Invalid target coin type.");
            }
            break;

        case "euro":
            Console.WriteLine("============================================================");
            Console.WriteLine("Type which coin you want to convert to:");
            CoinType = (Console.ReadLine() ?? "").ToLower();
            Console.WriteLine("============================================================");

            if (CoinType == "dolar")
            {
                Console.WriteLine("============================================================");
                Console.WriteLine("Your type is {0}!", CoinType);
                Console.WriteLine("how much do you want to convert?");
                decimal amount = Convert.ToDecimal(Console.ReadLine());
                Console.WriteLine("============================================================");
                Real realCoin = new Real();
                decimal result = realCoin.EuroToDolar(amount);

                Console.WriteLine("The value is {0}", result);
                Console.WriteLine("============================================================");
            }
            else if (CoinType == "real")
            {
                Console.WriteLine("============================================================");
                Console.WriteLine("Your type is {0}!", CoinType);
                Console.WriteLine("how much do you want to convert?");
                decimal amount = Convert.ToDecimal(Console.ReadLine());
                Real realCoin = new Real();
                decimal result = realCoin.EuroToReal(amount);

                Console.WriteLine("The value is {0}", result);
                Console.WriteLine("============================================================");
            }
            else
            {
                Console.WriteLine("Invalid target coin type.");
            }
            break;

        case "real":
            Console.WriteLine("============================================================");
            Console.WriteLine("Type which coin you want to convert to:");
            CoinType = (Console.ReadLine() ?? "").ToLower();
            Console.WriteLine("============================================================");

            if (CoinType == "dolar")
            {
                Console.WriteLine("============================================================");
                Console.WriteLine("Your type is {0}!", CoinType);
                Console.WriteLine("how much do you want to convert?");
                decimal amount = Convert.ToDecimal(Console.ReadLine());
                Real realCoin = new Real();
                decimal result = realCoin.RealToDolar(amount);

                Console.WriteLine("The value is {0}", result);
                Console.WriteLine("============================================================");
            }
            else if (CoinType == "euro")
            {
                Console.WriteLine("============================================================");
                Console.WriteLine("Your type is {0}!", CoinType);
                Console.WriteLine("how much do you want to convert?");
                decimal amount = Convert.ToDecimal(Console.ReadLine());
                Real realCoin = new Real();
                decimal result = realCoin.RealToEuro(amount);

                Console.WriteLine("The value is {0}", result);
                Console.WriteLine("============================================================");
            }
            else
            {
                Console.WriteLine("Invalid target coin type.");
            }
            break;

        default:
            Console.WriteLine("Invalid coin type.");
            break;
    }
}