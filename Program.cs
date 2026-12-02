using System.Reflection.Metadata.Ecma335;

namespace Basics_Session04
{
    internal class Program
    {

        //static void PrintWelcomeMessage()
        //{
        //    Console.WriteLine("Welcome to the Library!");
        //}

        //static void PrintBookTitle(string title)
        //{
        //    Console.WriteLine("Book title: " + title);
        //}
        //static void AddBonusPages(int pages)
        //{
        //    pages += 50;
        //}

        //static void ApplyDiscount(double[] prices) {
        //    prices[0] -= 5;



        //}


        //static void AddBonusPagesByRef(ref int pages)
        //{
        //    pages += 50;
        //}

        //static void ReplaceArray(ref double[] prices)
        //{
        //    prices = new double[] { 10.0, 12.5, 15.0 };
        //}

        //static bool TryGetPrice(string title, out double price)
        //{
        //    if (title == "Clean Code")
        //    {
        //        price = 25.5;
        //        return true;
        //    }
        //    else
        //    {
        //        price = 0;
        //        return false;
        //    }
        //}

        //static void PrintBookInfo(string title, int pages = 300)
        //{
        //    Console.WriteLine($"Book title: {title}, Pages: {pages}");
        //}

        static void PrintAllTitles(params string[] titles)
        {
            foreach (string title in titles)
            {
                Console.WriteLine(title);
            }
        }

        static void Main(string[] args)
        {
            #region
            //Q1.Create a one-dimensional array double[] prices with the values 25.5, 40.0, 33.75. Print
            // the second price(index 1).
            //double[] prices = { 25.5, 40.0, 33.75 };
            //Console.WriteLine(prices[1]);
            //Console.ReadLine();
            #endregion
            #region
            //Q2.Create a 2x2 multidimensional array int[,] shelfCopies where shelf 0 has 3, 5 copies and
            // shelf 1 has 1, 4 copies.Print the number of copies on shelf 1, slot 0.  
            //int[,] shelfCopies = { { 3, 5 }, { 1, 4 } };
            //Console.WriteLine(shelfCopies[1,0]);
            //Console.ReadLine();
            #endregion
            #region

            //Q3.Write a method called PrintWelcomeMessage that takes no parameters and prints
            //"Welcome to the Library!".Call it from Main.
            //PrintWelcomeMessage();
            //Console.ReadLine();
            #endregion
            #region
            //Q4.Write a method PrintBookTitle(string title) that prints "Book title: " + title. Call it with "Clean Code"
            //PrintBookTitle("Clean Code");
            //Console.ReadLine();
            #endregion
            #region
            //Q5.Write a method AddBonusPages(int pages) that adds 50 to pages. Call it with a variable
            //int pages = 400; and print pages afterward. What do you expect to see, and why?
            //int pages = 400;
            //AddBonusPages(pages);
            //Console.WriteLine(pages);
            //Console.ReadLine();
            // Output: 400
            // Because 'int' is a value type and is passed by value. 
            // The method modifies only a copy of the variable, leaving the original 'pages' variable unchanged.
            #endregion
            #region
            //Q6.Write a method ApplyDiscount(double[] prices) that subtracts 5 from prices[0]. Call it
            // with double[] prices = { 25.5, 40.0 }; and print prices[0] afterward.What do you expect to see, and why?
            //double[] prices = { 25.5, 40.0 };
            //ApplyDiscount(prices);
            //Console.WriteLine(prices[0]);
            //Console.ReadLine();
            // Output: 20.5
            //  Because arrays are reference types. 
            // Passing the array passes a reference to the original memory location, so changes inside the method affect the original array.
            #endregion
            #region
            //Q7.Rewrite the method from question 5 as AddBonusPagesByRef(ref int pages) using ref.
            //Call it and print pages afterward. How is the result different from question 5 ?

            //int pages = 400;
            //AddBonusPagesByRef(ref pages);
            //Console.WriteLine(pages);
            //Console.ReadLine();
            // Output: 450
            // using 'ref' passes the variable by reference (its memory address) instead of a copy, so the modification directly updates the original 'pages' variable.
            #endregion
            #region
            //Q8.Write a method ReplaceArray(ref double[] prices) that replaces prices entirely with a
            //new array { 10.0, 12.5, 15.0 }.Call it with your prices array and print prices.Length afterward.
            //double[] prices = { 25.5, 40.0 };
            //ReplaceArray(ref prices);
            //Console.WriteLine(prices.Length);
            //Console.ReadLine();
            #endregion
            #region
            //Q9.Write a method bool TryGetPrice(string title, out double price) that returns true and sets
            // price to 25.5 if title is "Clean Code", otherwise returns false and sets price to 0.Call it and print the price if found
            //TryGetPrice("Clean Code", out double price);
            //Console.WriteLine(price);
            //Console.ReadLine();
            #endregion
            #region
            //Q10.Write a method PrintBookInfo(string title, int pages = 300) where pages is optional. Call
            //it once with only a title, and once passing both a title and pages.
            //PrintBookInfo("Clean Code");
            //PrintBookInfo("The Programmer is good", 400);
            //Console.ReadLine();
            #endregion

            #region
            //Q11.Using the PrintBookInfo method from the question above, call it by naming the parameters, passing pages before title.
            //PrintBookInfo(pages: 400, title: "The Programmer is good");
            //Console.ReadLine();
            #endregion

            #region
            //Q12.Write a method PrintAllTitles(params string[] titles) that prints each title on its own line.
            //Call it with three book titles.
            PrintAllTitles("Program 1", "Program 2", "Program 3");
            Console.ReadLine();
            #endregion


        }
    }
}
