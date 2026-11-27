using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Question 01
            // Create a one-dimensional array double[] prices with the values 25.5, 40.0, 33.75 .
            // Print the second price(index 1).

            //double[] array = [25.5, 40.0, 33.75];
            //Console.WriteLine(array[1]); // => 40

            #endregion

            #region Question 02
            // Create a 2x2 multidimensional array int[,] shelfCopies
            // where shelf 0 has 3, 5 copies and shelf 1 has 1, 4 copies .
            // Print the number of copies on shelf 1, slot 0.

            //int[,] array = {
            //    { 3 , 5 }, 
            //    { 1 , 4 },
            //};
            //Console.WriteLine(array[1,0]); // => 1

            #endregion

            #region Question 03
            // Write a method called PrintWelcomeMessage that takes no parameters
            // and prints "Welcome to the Library!".Call it from Main.

            //PrintWelcomeMessage();
            //static void PrintWelcomeMessage()
            //{
            //    Console.WriteLine("Welcome to the Library!");
            //}

            #endregion

            #region Question 04
            //  Write a method PrintBookTitle(string title)
            //  that prints "Book title: " + title.
            //  Call it with "Clean Code".

            //PrintBookTitle("Clean Code"); // => Book title : Clean Code.
            //static void PrintBookTitle(string title)
            //{
            //    Console.WriteLine($"Book title : {title}.");
            //}


            #endregion

            #region Question 05
            // Write a method AddBonusPages(int pages) that adds 50 to pages.
            // Call it with a variable int pages = 400;
            // and print pages afterward.
            // What do you expect to see, and why?

            //int Pages = 400;
            //AddBonusPages(Pages);
            //Console.WriteLine(Pages);// => 400 
            //static void AddBonusPages(int pages)
            //{
            //    pages += 50;
            //}
            // Pages Don't Change Because i Pass Copy of Variable to Function.(Passing Value Type By Value Type)

            #endregion

            #region Question 06
            // Write a method ApplyDiscount(double[] prices) that subtracts 5 from prices[0].
            // Call it with double[] prices = { 25.5, 40.0 };
            // and print prices[0] afterward.
            // What do you expect to  see, and why?

            //double[] prices = { 25.5, 40.0 };
            //ApplyDiscount(prices);
            //Console.WriteLine(prices[0]); // 20.5
            //static double ApplyDiscount(double[] prices)
            //{
            //    return prices[0] -= 5;
            //}
            //// prices[0] Will Change Because i Pass Reference of Original Array to Fuction (Passing Reference by Value)

            #endregion

            #region Question 07
            // Rewrite the method from question 5 as AddBonusPagesByRef (ref int pages) using ref.
            // Call it and print pages afterward.
            // How is the result different from question 5 ?

            //int Pages = 400;
            //AddBonusPages(ref Pages);
            //Console.WriteLine(Pages);// => 450 
            //static int AddBonusPages(ref int pages)
            //{
            //    return pages += 50;
            //}
            // Q:5  Pages Not  Change Because i Pass to Function   Copy    of Variable .(Passing Value  By   Value   )
            // Here Pages Will Change Because i Pass to Function Reference of Variable .(Passing Value  By Reference )


            #endregion

            #region Question 08
            // Write a method ReplaceArray(ref double[] prices)
            // that replaces prices entirely with a new array { 10.0, 12.5, 15.0 }.
            // Call it with your prices array and print prices.Length afterward.

            //double []pricesArray = { 12.4 , 15 , 44.9 , 50  };
            //ReplaceArray(ref pricesArray);
            //Console.WriteLine(pricesArray.Length); // => 3
            //static void ReplaceArray(ref double[] prices)
            //{
            //    prices = new double[] { 10.0, 12.5, 15.0 };

            //}
            // ReAssign With    Reference Change Original Variable
            // ReAssign Without Reference Don't Change Original Value

            #endregion

            #region Question 09
            // Write a method bool TryGetPrice(string title, out double price)
            // that returns true and sets price to 25.5 if title is "Clean Code",
            // otherwise returns false and sets price to 0.
            // Call it and print the price if found

            // Passing By Out

            //string title = "Clean Code";
            //bool b = TryGetPrice(title, out double price);
            //Console.WriteLine(price); // => 25.5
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

            #endregion

            #region Question 10
            // Write a method PrintBookInfo(string title, int pages = 300) where pages is optional.
            // Call it once with only a title, and once passing both a title and pages.

            // Optional Parameter

            //PrintBookInfo("Clean Code");       // => Title : Clean Code and Pages : 300 (Default Parameter)
            //PrintBookInfo("Clean Code",400);   // => Title : Clean Code and Pages : 400
            //static void PrintBookInfo(string title, int pages = 300)
            //{
            //    Console.WriteLine($"Title : {title} and Pages : {pages}");
            //}

            #endregion

            #region Question 11
            // Using the PrintBookInfo method from the question above,
            // call it by naming the parameters, passing pages before title.

            // Passing By Name

            //PrintBookInfo(pages : 400 , title : "Clean Code" );   // => Title : Clean Code and Pages : 400
            //static void PrintBookInfo(string title, int pages = 300)
            //{
            //    Console.WriteLine($"Title : {title} and Pages : {pages}");
            //}

            #endregion

            #region Question 12
            // Write a method PrintAllTitles(params string[] titles)
            // that prints each title on its own line.
            // Call it with three book titles.

            //string Title1 = "Java";
            //string Title2 = "Python";
            //string Title3 = "Assembly";
            //PrintAllTitles(Title1, Title2, Title3);
            //static void PrintAllTitles(params string[] titles)
            //{
            //    foreach (string title in titles)
            //        Console.WriteLine(title);

            //}
            #endregion

        }
    }
}
