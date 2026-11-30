namespace ConsoleApp3
{
    internal class Program
    {
        static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library");
        }

        static void PrintBookTitle(string title)
        {
            Console.WriteLine($"Book Title: {title}");
        }
        static void AddBonusPages(int pages)
        {
            pages += 50;

        }

        static void AddBonusPagesByRef(ref int pages)
        {
            pages += 50;

        }

        static void ApplyDiscount(double[] prices)
        {
            prices[0] -= 5;
        }

        static void ReplaceArray(ref double[] prices)
        {
            prices = new double[] { 10.0, 12.5, 15.0 };
        }

        static bool TryGetPrice(string title, out double price)
        {
            if (title == "Clean Code")
            {
                price = 25.5;
                return true;
            }
            else
            {
                price = 0.0;
                return false;
            }
        }

        static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine($" Title: {title}, Pages: {pages}");
        }

        static void PrintAllTitles(params string[] titles)
        {
            foreach (string title in titles)
            {
                Console.WriteLine(title);
            }
        }

        static void Main(string[] args)
        {
            //Q1

            double[] prices = { 25.5, 40.0, 33.75 };
            Console.WriteLine(prices[1]);



            //Q2

            int[,] shelfCopies = { { 3, 5 }, { 1, 4 } };
            Console.WriteLine(shelfCopies[1, 0]);


            //Q3

            PrintWelcomeMessage();


            //Q4

            PrintBookTitle("Clean Code");


            //Q5

            int pages = 400;
            AddBonusPages(pages);
            Console.WriteLine(pages);
            //the output will be 400 because the AddBonusPages method does not modify the original variable pages, it only modifies a copy of it.


            //Q6

            double[] prices1 = { 25.5, 40.0 };
            ApplyDiscount (prices1);
            Console.WriteLine(prices1[0]);
            //the output will be 20.5 because the ApplyDiscount method modifies the original array prices1, so the first element of the array is reduced by 5.


            //Q7

            int pages1 = 400;
            AddBonusPagesByRef(ref pages1);
            Console.WriteLine(pages1);
            //the output will be 450 because the AddBonusPagesByRef method modifies the original variable pages1, as it is passed by reference.


            //Q8

            ReplaceArray(ref prices1);
            Console.WriteLine(prices1.Length);
            //the output will be 3 because the ReplaceArray method replaces the original array prices1 with a new array of length 3.


            //Q9

            double price1;
            if (TryGetPrice("Clean Code", out price1))
            {
                Console.WriteLine($"The price is {price1}");
            }


            //Q10

            PrintBookInfo("Clean Code");
            PrintBookInfo("Clean Code", 400);


            //Q11

            PrintBookInfo(pages: 500, title: "Clean Code");


            //Q12

            PrintAllTitles("Clean Code", "Refactoring", "Design Patterns");

        }

    }
}    
