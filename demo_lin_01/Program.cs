using demo_lin_01.Data;
using System.Text.RegularExpressions;

namespace demo_lin_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region implicity type local variable

            #region var [most recommended]

            // C# 3.0

            var name = "ahmed";
            // compiler will detect the datatype of varliable at compilation time based on i

            // var x = null; // invalid

            name = null; // valid
                         //name = 1;    // invalid

            //var y; // invalid

            // cannot use keyword 'var' in parameter or return type or attribute
            // we use it only for local variables

            #endregion

            #region dynamic

            // C# 4.0
            // not type safe

            //dynamic data = "ali";
            //// CLR will detect the datatype of veriable at run time

            //data = 5;
            //data = true;
            //data = 20.20;

            //dynamic x;

            //dynamic y = null;
            //Console.WriteLine(data);

            #endregion

            #endregion

            #region extention method

            // method reverse number => 123 => 321

            //List<int> numbers = new List<int>();

            // method revese 

            //int x = 12345;

            //int y = x.Reverse();
            //Console.WriteLine(y);
            #endregion

            #region anonymous type

            //employee emp = new employee() { id = 10, name = "ahmed", salary = 5000 };

            //object emp01 = new { id = 10, name = "ahmed", salary = 5000 };

            // anonymous type
            //var emp02 = new { id = 10, name = "ahmed", salary = 5000 };
            //Console.WriteLine(emp02.GetType().Name); // f__anonymoustype0`3

            //var emp04 = new { id = emp02.id, name = emp02.name, salary = 10000 };
            //Console.WriteLine(emp04.GetType().Name); // f__anonymoustype0`3

            //var emp05 = new { Id = 10, name = "ahmed", salary = 4000 };
            //Console.WriteLine(emp05.GetType().Name); // f__anonymoustype1`3

            //var emp06 = new { id = 10, name = "ahmed", salary = 5000 , age = 25};
            //Console.WriteLine(emp06.GetType().Name); // f__anonymoustype2`4
            //Console.WriteLine("============================================");
            //Console.WriteLine("============================================");
            //Console.WriteLine(emp02);
            //Console.WriteLine(emp04);
            //Console.WriteLine(emp05);
            //Console.WriteLine(emp06);
            #endregion

            #region what is LINQ

            /*
             *  - language integrated query
             *  - +40 operators [mothods]
             *  - DQL => data query language => SQL sever
             *  - linq set of operators
             *  _ extention methods existed in interface "IEnumuerable"
             *  _ all implemention of these methods existed in class "enumerable"
             *  _ LINQ operators divided into 13 category
             */

            //List<int> numbers = new List<int>() { 1, 2, 3 , 4 , 5 ,6 ,7 , 8 , 9, 10 };

            // oddNumbers
            // number % 2 == 1
            // where()

            //List<int> oddNums = numbers.Where(num => num % 2 == 1).ToList();

            //foreach (int num in oddNums)
            //    Console.WriteLine(num);

            #endregion

            #region LINQ syntax

            #region fluent syntax

            //List<int> nums = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            //// 1. call LINQ operator as method
            //// enumberable class

            //var oddNums = Enumerable.Where(nums, n => n % 2 == 1);
            //foreach (int num in oddNums)
            //    Console.WriteLine(num);

            //// 2. call linq operator as extention method
            //var oddnums = nums.Where(n => n % 2 == 1);
            //foreach (int num in oddnums)
            //    Console.WriteLine(num);

            #endregion

            #region query syntax

            // select
            // from
            // where

            // from =>  where => select
            // must start with keyword 'from'
            // must end with keyword 'select' or 'groupby'

            //List<int> nums = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            //var oddnums = from n in nums
            //              where n % 2 == 1
            //              select n;

            //foreach (var num in oddnums)
            //    Console.WriteLine(num);

            #endregion

            #endregion

            #region LINQ execution ways

            #region deferred execution

            //List<int> nums = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            //var oddnums = nums.Where(n  => n % 2 == 1); // 1 3 5 7 9

            //nums.AddRange(new int[] { 11, 12, 13, 14, 15 });

            //foreach (int num in oddnums)
            //    Console.WriteLine(num);

            #endregion

            #region immediate execution

            //List<int> nums = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            //var oddnums = nums.Where(n => n % 2 == 1).ToList(); // 1 3 5 7 9

            //nums.AddRange(new int[] { 11, 12, 13, 14, 15 });

            //foreach (int num in oddnums)
            //    Console.WriteLine(num);

            //// casting operators | aggregate operators | elements operators

            #endregion

            #endregion

            #region data setup

            Console.WriteLine(ListGenerator.ProductList[0]);
            Console.WriteLine(ListGenerator.CustomerList[0]);
            #endregion

            #region filteration [restricyion] operations

            // where operator
            // deferred exec

            #region get element out of stock

            // unitsInStock == 0

            // fluent
            //var result = ListGenerator.ProductList.Where(p => p.UnitsInStock == 0);

            //// query
            //result = from p in ListGenerator.ProductList
            //         where p.UnitsInStock == 0
            //         select p;


            //foreach (var unit in result)
            //    Console.WriteLine(unit);

            #endregion

            #region get products in stock and in category "meat"

            //// fluent
            //var result = ListGenerator.ProductList.Where(p => p.UnitsInStock > 0 && p.Category == "meat/Poultry");

            //// query
            //result = from p in ListGenerator.ProductList
            //         where p.UnitsInStock > 0 && p.Category == "meat/Poultry"
            //         select p;


            //foreach (var unit in result)
            //    Console.WriteLine(unit);

            #endregion

            #region get from first 10 products , the products are out of stock

            //// indexed where
            //// indexed where valid only with fluent syntax
            //var result = ListGenerator.ProductList.Where((P, I) => I < 10 && P.UnitsInStock == 0);

            //foreach (var unit in result)
            //    Console.WriteLine(unit);
            #endregion

            #region ordering operators

            #region get products ordered by price ASC

            //// fluent
            //var result = ListGenerator.ProductList.OrderBy(p => p.UnitPrice);

            //// query
            //result = from p in ListGenerator.ProductList
            //         orderby p.UnitPrice
            //         select p;


            //foreach (var unit in result)
            //    Console.WriteLine(unit);

            #endregion

            #region get products ordered by price desc

            //// fluent
            //var result = ListGenerator.ProductList.OrderByDescending(p => p.UnitPrice);

            //// query
            //result = from p in ListGenerator.ProductList
            //         orderby p.UnitPrice descending
            //         select p;


            //foreach (var unit in result)
            //    Console.WriteLine(unit);

            #endregion

            #region get products ordered by price ASC and number of items in stock

            //// fluent
            //var result = ListGenerator.ProductList.OrderBy(p => p.UnitPrice).ThenBy(p => p.UnitsInStock);

            //// query
            //result = from p in ListGenerator.ProductList
            //         orderby p.UnitPrice , p.UnitsInStock
            //         select p;


            //foreach (var unit in result)
            //    Console.WriteLine(unit);

            #endregion

            #endregion

            #region transformation (projection) opereators

            // select | selectMany

            #region get product name

            //var result = ListGenerator.ProductList.Select(p => p.ProductName);

            //foreach (var unit in result)
            //    Console.WriteLine(unit);

            #endregion

            #region get customer name

            //// fluent
            ////var result = ListGenerator.CustomerList.SelectMany(c => c.Orders);

            //// query
            //var result = from c in ListGenerator.CustomerList
            //             select c.CustomerName;


            //           foreach (var unit in result)
            //    Console.WriteLine(unit);

            #endregion

            #region get customers orders

            // fluent
            //var result = ListGenerator.CustomerList.SelectMany(c => c.Orders);

            // query
            //var result = from c in ListGenerator.CustomerList
            //             from o in c.Orders
            //             select o;

            //foreach (var unit in result)
            //    Console.WriteLine(unit);

            #endregion

            #region get product id and product name

            // fluent
            //var result = ListGenerator.ProductList
            //    .Select(p => new { ID = p.ProductID, Name = p.ProductName });
            // query
            //result = from p in ListGenerator.ProductList
            //         select new
            //         {
            //             ID = p.ProductID,
            //             Name = p.ProductName
            //         };

            // foreach (var unit in result)
            //     Console.WriteLine(unit);

            #endregion

            #region get product in stock and applay discount 10%

            //// fluent
            //var result = ListGenerator.ProductList.Where(p => p.UnitsInStock > 0)
            //                                      .Select(p => new
            //                                      {
            //                                          id = p.ProductID,
            //                                          name = p.ProductName,
            //                                          oldPrice = p.UnitPrice,
            //                                          newPrice = p.UnitPrice - (p.UnitPrice * 0.1m)
            //                                      });
            //// query
            //result = from p in ListGenerator.ProductList
            //         where p.UnitsInStock > 0
            //         select new
            //         {
            //             id = p.ProductID,
            //             name = p.ProductName,
            //             oldPrice = p.UnitPrice,
            //             newPrice = p.UnitPrice - (p.UnitPrice * 0.1m)
            //         };


            //foreach (var unit in result)
            //    Console.WriteLine(unit);

            #endregion

            #endregion

            #region element operators

            // immediate exec
            // valid only with fluent syntax ;)

            // first() => may through exception if list is empty
            //            var result = ListGenerator.ProductList.First();

            // last() => may through exception if list is empty
            //            var result = ListGenerator.ProductList.Last();

            // firstOrDefault() => handle Exception
            // lastOrDefault() => handle Exception
            //var result = ListGenerator.ProductList.FirstOrDefault(p => p.UnitsInStock == 0);
            //var result = ListGenerator.ProductList.LastOrDefault();

            //            foreach (var unit in result)
            //                Console.WriteLine(unit);

            // ================================================================================
            // ================================================================================

            // elementAt() | elementAtOrDefault()

            //var result = ListGenerator.ProductList.ElementAt(0);
            //var result = ListGenerator.ProductList.ElementAtOrDefault(100);

            //Console.WriteLine(result);

            // ================================================================================
            // ================================================================================

            // single() => search for it (self_study)

            // ================================================================================
            // ================================================================================

            // ;) query syntax

            //var result = (from p in ListGenerator.ProductList
            //             where p.UnitsInStock == 0
            //             select new
            //             {
            //                 p.ProductID,
            //                 p.ProductName,
            //                 p.UnitsInStock
            //             }).FirstOrDefault();

            //Console.WriteLine(result);

            #region aggregate operators

            // immediate exec

            // count
            //var result = ListGenerator.ProductList.Count();
            //var result = ListGenerator.ProductList.Count(p => p.UnitsInStock == 0);

            // ================================================================================
            // ================================================================================
            // min() , max()

            //var result = ListGenerator.ProductList();
            //var result = ListGenerator.ProductList.Min(p => p.UnitPrice);

            //var result = (from p in ListGenerator.ProductList
            //              select p.UnitPrice).Min();

            // ================================================================================
            // ================================================================================

            // average() | sum()

            //var result = ListGenerator.ProductList.Sum(p => p.UnitPrice);
            //var result = ListGenerator.ProductList.Average(p => p.UnitPrice);

            // ================================================================================
            // ================================================================================

            // concat , +
            // aggregate

            //string[] names = { "hossam", "elden", "mostafa" };

            //var result = names.Aggregate((s1, s2) => $"{s1} {s2}"); // hossam elden mostafa

            //Console.WriteLine(result);
            #endregion

            #endregion

            #endregion



        }
    }
}
