using System;
using System.Runtime.Intrinsics.Arm;
using System.Threading;
using static LINQ_1.ListGenerator;
namespace LINQ_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1.1
            var Result = ProductsList.Where(p => p.UnitsInStock == 0)
                           .Select(p => p.ProductName);

            foreach (var name in Result)
            {
                Console.WriteLine(name);
            }

            #endregion



            Console.WriteLine("/////////////////////////////////////////");


            #region Q1.2
            var ProductsInStock = from p in ProductsList where p.UnitsInStock>0 && p.UnitPrice>3.0m select p.ProductName;
            foreach (var prod in ProductsInStock)
            {
                Console.WriteLine(prod);
            }


            #endregion


            Console.WriteLine("/////////////////////////////////////////");
            #region Q1.3


            string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            var shortNamedDigits = digits.Where((digit, index) => digit.Length < index);
            foreach (var digit in shortNamedDigits)
            {
                Console.WriteLine(digit);
            }
            #endregion

            Console.WriteLine("/////////////////////////////////////////");
            #region Q2.1

            var FirstOutOfStock = ProductsList.Where(P=>P.UnitsInStock==0).FirstOrDefault();
            Console.WriteLine(FirstOutOfStock);

            #endregion
            Console.WriteLine("/////////////////////////////////////////");
            #region Q2.2
            var FirstProdAbove1000=ProductsList.Where(P=>P.UnitPrice>1000).FirstOrDefault();
            Console.WriteLine(FirstProdAbove1000);
            #endregion
            Console.WriteLine("/////////////////////////////////////////");
            #region Q2.3
            int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var SecondNumb=Arr.Where((num)=>num>5).ElementAt(1);
            Console.WriteLine(SecondNumb);


            #endregion

            Console.WriteLine("/////////////////////////////////////////");
            #region Q3.1
            int[] Arr1 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var CountOfArray= Arr1.Count((P)=>P%2==1);
            Console.WriteLine(CountOfArray);
            #endregion

            Console.WriteLine("/////////////////////////////////////////");
            #region Q3.2
            var HowManyOrdedrs = CustomersList.Select(c => new
            {
                CustomerName = c.CustomerName,
                OrderCount = c.Orders.Length
            });

            foreach (var customer in HowManyOrdedrs)
            {
                Console.WriteLine($"Customer: {customer.CustomerName}, Orders: {customer.OrderCount}");
            }
            #endregion

            #region Q3.3

            var CategoriesList = from P in ProductsList
                                 group P by P.Category into g
                                 select new
                                 {
                                     CategoryName = g.Key,
                                     OrderCount = g.Count()
                                 };



            #endregion

            #region Q3.4
            int[] Arr2 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var Sum= Arr2.Sum();
            Console.WriteLine(Sum);
            #endregion


            #region Q4.1
            var sortedProducts = ProductsList.OrderBy(p => p.ProductName);

            Console.WriteLine("--- Products Sorted by Name (A-Z) ---");
            foreach (var product in sortedProducts)
            {
                Console.WriteLine(product.ProductName);
            }
            #endregion
            #region Q4.2
            string[] arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var myComparer = new StringComp();    
            var sortedWords = arr.OrderBy(word => word,myComparer);

           
            foreach (var word in sortedWords)
            {
                Console.WriteLine(word);
            }
            #endregion


            #region Q4.3
            var sortedProducts1 = ProductsList.OrderByDescending(p => p.UnitsInStock);

            
            foreach (var product in sortedProducts1)
            {
                Console.WriteLine($"{product.ProductName}: {product.UnitsInStock} units");
            }
            #endregion
            #region Q4.4
            string[] Arr4 = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            var SortedAlpha = Arr4.OrderBy(n => n.Length).ThenBy(n => n);
            foreach (var digit in SortedAlpha)
            {
                Console.WriteLine(digit);
            }
            #endregion
            #region Q4.5
            string[] Arr5 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var sortedins=Arr5.OrderBy(P=>P.Length).ThenBy(P=>P,myComparer);
            foreach (var word in sortedWords)
            {
                Console.WriteLine(word);
            }
            #endregion

            #region Q4.6
            var sortedList=ProductsList.OrderBy(P=>P.Category).ThenByDescending(P=>P.UnitPrice);
            #endregion
            #region Q4.7
            string[] Arr6 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var sortByWord=Arr6.OrderBy(n=>n.Length).ThenByDescending(n=>n,myComparer);
            #endregion
            Console.WriteLine("/////////////////////////////////////////4.8");
            #region Q4.8
            string[] Arr7 = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            var Iwords = Arr7.Where(n => n.Contains("i"));
            foreach (var word in Iwords) { 
                Console.WriteLine($"{word}");
            }
            #endregion



            #region Q5.1
            var justNames = ProductsList.Select(P => P.ProductName);
            foreach (var j in justNames)
            {
                Console.WriteLine(j);
            }
            #endregion
            #region Q5.2
            string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            var upperLowerSequence = words.Select(w => new {
                Upper = w.ToUpper(),
                Lower = w.ToLower()
            });
            #endregion

            #region Q5.3
            var seq = from P in ProductsList
                      select new { price = P.UnitPrice} ;

            #endregion
            Console.WriteLine("/////////////////////////////////////////5.4");
            #region Q5.4
            int[] Arr8 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var check=Arr8.Select((n,Index)=> n.Equals(Index) ) ;

            #endregion
            #region Q5,5
            int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            int[] numbersB = { 1, 3, 5, 7, 8 };

            var checkGreater= from a in numbersA
                              from b in numbersB
                              where a<b
                              select new {NumbersA=a,NumbersB=b};
            
            foreach(var C in checkGreater)
            {
                Console.WriteLine($"{C.NumbersA} is less than {C.NumbersB}");
            }
            #endregion
            #region Q5.6
            var cheapOrders = from c in CustomersList
                              from o in c.Orders
                              where o.Total < 500.00m
                              select new
                              {
                                  c.CustomerName,
                                  o.OrderID,
                                  o.Total
                              };

            foreach (var order in cheapOrders)
            {
                Console.WriteLine($"Customer: {order.CustomerName}, Order ID: {order.OrderID}, Total: {order.Total:C}");
            }
            #endregion
        }
    }
}
