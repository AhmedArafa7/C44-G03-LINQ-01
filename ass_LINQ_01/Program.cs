using ass_LINQ_01.Data;
using System.Runtime.Intrinsics.Arm;
using System.Threading;

namespace ass_LINQ_01
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region LINQ - Restriction Operators

            #region 1. Find all products that are out of stock.

            //var result = ListGenerator.ProductList.Where(p => p.UnitsInStock == 0);

            //foreach (var unit in result)
            //    Console.WriteLine(unit);

            #endregion

            #region 2. Find all products that are in stock and cost more than 3.00 per unit.

            //var result = ListGenerator.ProductList.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3);

            //foreach (var unit in result)
            //    Console.WriteLine(unit);

            #endregion

            #region 3. Returns digits whose name is shorter than their value.

            //String[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var result = Arr.Where((p, i) => p.Length > i);

            //foreach (var unit in result)
            //    Console.WriteLine(unit);

            #endregion

            #endregion

            #region LINQ - Element Operators

            #region 1. Get first Product out of Stock 

            //var result = ListGenerator.ProductList.Where((p, i) => i < 1 && p.UnitsInStock == 0);

            //foreach (var unit in result)
            //    Console.WriteLine(unit);

            #endregion

            #region 2. Return the first product whose Price > 1000, unless there is no match, in which case null is returned.

            //var result = ListGenerator.ProductList.FirstOrDefault(p => p.UnitPrice > 1);

            //Console.WriteLine(result);

            #endregion

            #region 3. Retrieve the second number greater than 5 

            #endregion


            #endregion

            #region LINQ - Aggregate Operators

            #region 1. Uses Count to get the number of odd numbers in the array

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = Arr.Count(p => (p % 2) == 1);

            //Console.WriteLine(result);

            #endregion

            #region 2. Return a list of customers and how many orders each has.

            //var result = ListGenerator.CustomerList;

            //foreach (var unit in result)
            //{
            //    Console.WriteLine($"CustomerName : {unit.CustomerName}, Orders : ");
            //    foreach (var item in unit.Orders)
            //        Console.WriteLine(item);
            //}

            #endregion

            #region 3. Return a list of categories and how many products each has

            //var result = ListGenerator.ProductList;

            //foreach (var unit in result)
            //    Console.WriteLine($"category : {unit.Category} , count : {unit.UnitsInStock}");

            #endregion

            #region 4. Get the total of the numbers in an array.

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = Arr.Sum();

            //Console.WriteLine($"total = {result});

            #endregion

            #region 5. Get the total number of characters of all words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).

            //string[] dictionary_english = File.ReadAllLines("dictionary_english.txt");

            //var result = dictionary_english.Sum(p => p.Length);

            //Console.WriteLine(result);

            #endregion

            #region 6. Get the length of the shortest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).

            //string[] dictionary_english = File.ReadAllLines("dictionary_english.txt");

            //Console.WriteLine(dictionary_english.Min(p => p.Length));

            #endregion

            #region 7. Get the length of the longest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).

            //string[] dictionary_english = File.ReadAllLines("dictionary_english.txt");

            //Console.WriteLine(dictionary_english.Max(p => p.Length));

            #endregion

            #region 8. Get the average length of the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).

            //string[] dictionary_english = File.ReadAllLines("dictionary_english.txt");

            //Console.WriteLine(dictionary_english.Average(p => p.Length));

            #endregion


            #endregion

            #region LINQ - Ordering Operators

            #region 1. Sort a list of products by name

            //var result = ListGenerator.ProductList.OrderBy(p => p.ProductName);

            //foreach (var unit in result)
            //    Console.WriteLine(unit);

            #endregion

            #region 2. Uses a custom comparer to do a case-insensitive sort of the words in an array.

            #endregion

            #region 3. Sort a list of products by units in stock from highest to lowest.

            //var result = ListGenerator.ProductList.OrderByDescending(p => p.UnitsInStock);

            //foreach (var unit in result)
            //    Console.WriteLine(unit);

            #endregion

            #region 4. Sort a list of digits, first by length of their name, and then alphabetically by the name itself.

            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};

            //var result = Arr.OrderBy(p => p.Length).ThenBy(p => p[0]);

            //foreach (var unit in result)
            //    Console.WriteLine(unit);

            #endregion

            #region 5. Sort first by-word length and then by a case-insensitive sort of the words in an array.

            #endregion

            #region 6. Sort a list of products, first by category, and then by unit price, from highest to lowest.

            //var result = ListGenerator.ProductList.OrderByDescending(p => p.Category).ThenByDescending(p => p.UnitPrice);

            //foreach (var unit in result)
            //    Console.WriteLine(unit);

            #endregion

            #region 7. Sort first by-word length and then by a case-insensitive descending sort of the words in an array.

            #endregion

            #region 8. Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.

            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};

            //var Arr2 = Arr.Where(p => p[1] == 'i');

            //foreach (var unit in Arr2)
            //    Console.WriteLine(unit);

            #endregion

            #endregion

            #region LINQ – Transformation Operators

            #region 1. Return a sequence of just the names of a list of products.

            //var result = ListGenerator.ProductList.OrderBy(p => p.ProductName);

            //foreach (var unit in result)
            //    Console.WriteLine($"name : {unit}");

            #endregion

            #region 2. Produce a sequence of the uppercase and lowercase versions of each word in the original array (Anonymous Types).

            //String[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };

            //var result = words.SelectMany(p => new[] {p.ToUpper(), p.ToLower() });

            //foreach (var unit in result)
            //    Console.WriteLine(unit);

            #endregion

            #region 3. Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type.

            //var result = ListGenerator.ProductList.Select(p => new
            //{
            //    p.ProductID,
            //    p.ProductName,
            //    price = p.UnitPrice
            //});

            //foreach (var unit in result)
            //    Console.WriteLine(unit);
            #endregion

            #region 4. Determine if the value of int in an array matches their position in the array.

            int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //Console.WriteLine("number: in-place?");

            //for (int i = 0; i < Arr.Length; i++)
            //    Console.WriteLine($"{i}: {Arr[i] == i}");

            #endregion

            #region 5. Returns all pairs of numbers from both arrays such that the number from numbersA is less than the number from numbersB.

            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };

            //int less;

            //for (int i = 0; i < numbersA.Length; i++) {
            #endregion

            #region 6. Select all orders where the order total is less than 500.00.

            //var result = ListGenerator.CustomerList.SelectMany(p => p.Orders).Where(p => p.Total > 500);

            //foreach (var unit in result)
            //    Console.WriteLine(unit);

            #endregion

            #region 7. Select all orders where the order was made in 1998 or later.

            //var result = ListGenerator.CustomerList.SelectMany(p => p.Orders).Where(p => p.OrderDate > 0/0/1998);

            //foreach (var unit in result)
            //    Console.WriteLine(unit);

            #endregion

            #endregion

        }
    }
}
