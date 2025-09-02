
using System.Diagnostics;
using System.Text.RegularExpressions;
using static C_Linq.ListGenerator;
namespace C_Linq
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //var employee = new { Id = 1, Name = "shahd" };

            //dynamic x = 10;
            //x = "shahd";


            //int num = 12345;

            //Console.WriteLine(num.Reverse());

            //List<int> numbers = [ 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 ];

            //fluent syntax

            //1 using static method
            // IEnumerable<int> res;
            //res= Enumerable.Where<int>(numbers,x => x % 2 == 1);

            //2 using extension method

            //res = numbers.Where(x => x % 2 == 1);

            //foreach (var x in res)
            //{
            //    Console.WriteLine(x);
            //}

            //Query syntax

            //res = from n in numbers
            //                   where n % 2 == 1
            //                   select n;




            //foreach (var x in res)
            //{
            //    Console.WriteLine(x);
            //}


            //Deffered Execution  latest version of data

            // res = numbers.Where(x => x % 2 == 0);

            //numbers.AddRange(new List<int> { 11, 12, 13, 14, 15 });

            //foreach (var x in res)
            //{
            //    Console.WriteLine(x);
            //}


            //Immediate Execution

            //res = numbers.Where(x => x % 2 == 0).ToList();

            //numbers.AddRange(new List<int> { 11, 12, 13, 14, 15 });

            //foreach (var x in res)
            //{
            //    Console.WriteLine(x);
            //}





            //var result = ProductList.Where(s => s.UnitsInStock == 0);

            //result = from x in ProductList
            //         where x.UnitsInStock == 0
            //         select x;

            //Indexed Where : valid only for fluent syntax
            // result = ProductList.Where((p, i) => p.UnitsInStock == 0 && i < 10);

            // var result = ProductList.Select(s=>s.UnitPrice);
            // var result = ProductList.Select((s, i) => $"{ i+1} :{s.UnitPrice }");

            //var result = CustomerList.SelectMany(s => s.Orders);



            //   var result = ProductList.Select(p => new  {  p.ProductID,  p.ProductName });

            //var result = from p in CustomerList
            //             from o in p.Orders
            //             select o;

            //var result = CustomerList.SelectMany(c => c.Orders, (c, o) => new { c, o });





            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.c.CustomerName} :: {item.o}");
            //}



            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}



            #region assignment 1

            #region part1
            //1
            //var res = ProductList.Where(x => x.UnitsInStock == 0);


            ////2
            //res = ProductList.Where(s => s.UnitsInStock > 0 && s.UnitPrice > 3);

            ////3
            // string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var result = Arr.Where((s, i) => s.Length < i).ToArray();

            #endregion

            #region part2

            //1
            //  var result = ProductList.OrderBy(s => s.ProductName);


            //2

            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //Array.Sort(Arr);


            //3
            // result=ProductList.OrderByDescending(s=>s.UnitsInStock);

            //4
            //var result02 = Arr.OrderByDescending(s => s.Length).ThenBy(s => s);


            //5
            // var result03 = Arr.OrderByDescending(s => s.Length).ThenBy(s => s);

            //6
            // var res = ProductList.OrderByDescending(s => s.Category).ThenByDescending(s => s.UnitPrice);



            //7

            //var result05 = from s in Arr
            //               where s[1] == 'i' 
            //               select s;


            //  result05 = Arr.Where(s => s[1] == 'i').Reverse();


            #endregion

            #region part3

            //1
            //var res = ProductList.Select(s => s.ProductName);


            //2
            //string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            //var res = words.Select(s => new {upper= s.ToUpper(), lower = s.ToLower() });

            //3

            // var res = ProductList.Select(s => new { s.ProductName, Price = s.UnitPrice });

            //4
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var res = Arr.Select((s, i) => new
            //{
            //    s,
            //    r = (s == i)?"True":"False"
            //});

            //5
            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };

            //var res = numbersA.SelectMany(a => numbersB, (a, b) => new { a, b })
            //    .Where(x => x.a < x.b)
            //    .Select(x => new { s = x.a, r = x.b });


            //6

            // var res=CustomerList.SelectMany(c => c.Orders, (c, o) => new { c.CustomerName, o.Total }).Where(x=> x.Total <500.00m);

            //7

            //var res = CustomerList.SelectMany(c => c.Orders, (c, o) => new { c.CustomerName, o.OrderDate }).Where(x => x.OrderDate.Year >= 1998);

            //foreach (var item in res)
            //{
            //    Console.WriteLine(item);
            //}




            #endregion




            #endregion

            //var res = ProductList.ElementAt(2);

            // var res=ProductList.First(x=>x.UnitsInStock == 0);


            //var res = ProductList.Where(x => x.UnitsInStock == 0).Count();
            //res=ProductList.Count(x => x.UnitsInStock == 0);

            // var res = ProductList.Max(x=>x.UnitsInStock);

            // var  res=ProductList.MinBy(x => x.UnitPrice);

            // var res=ProductList.Sum(x=>x.UnitPrice);

            // var res= ProductList.Average(x => x.UnitPrice);

            //string[]names = { "shahd", "ahmed", "ali", "sara", "mona" };
            //string message = "Hello";
            //var res = names.Aggregate((str01, str02) => $"{str01} {str02}");
            // var res = names.Aggregate(message, (str01, str02) => $"{str01} {str02}");
            //var res = names.Aggregate(message, (str01, str02) => $"{str01} {str02}", x => x.Replace(" ", "."));

            //List<Product> products = ProductList.Where(p=>p.UnitsInStock==0).ToList();

            //Dictionary<long, Product> dict = ProductList.Where(p => p.UnitsInStock == 0).ToDictionary(p => p.ProductID,p=>p);

            //Console.WriteLine(products);


            //var res = Enumerable.Range(0, 100);
            //var res = Enumerable.Repeat(new Product() { UnitPrice = 100 }, 10);

            //var res=Enumerable.Empty<Product>();

            //foreach (var item in res) { Console.WriteLine(item); }


            //var seq01 = Enumerable.Range(1, 20);
            //var seq02 = Enumerable.Range(11, 10);

            //var res=seq01.Union(seq02);
            //var res=seq01.Concat(seq02);
            //var res= seq01.Intersect(seq02);
            //var res=seq02.Except(seq01);

            //foreach (var item in res)
            //{
            //    Console.WriteLine(item);
            //}


            //var seq01 = new List<Product>()
            //{
            //     new Product() {ProductID = 1, ProductName = "Chai", Category = "Beverages",
            //                UnitPrice = 18.00M, UnitsInStock = 100},
            //     new Product{ ProductID = 2, ProductName = "Chang", Category = "Beverages",
            //            UnitPrice = 19.0000M, UnitsInStock = 17 },
            //     new Product{ ProductID = 3, ProductName = "Aniseed Syrup", Category = "Condiments",
            //            UnitPrice = 10.0000M, UnitsInStock = 13 },
            //     new Product{ ProductID = 4, ProductName = "Chef Anton's Cajun Seasoning", Category = "Condiments",
            //            UnitPrice = 22.0000M, UnitsInStock = 53 },
            //     new Product{ ProductID = 5, ProductName = "Chef Anton's Gumbo Mix", Category = "Condiments",
            //            UnitPrice = 21.3500M, UnitsInStock = 0 }
            //};

            //var seq02 = new List<Product>()
            //{

            //    new Product{ ProductID = 4, ProductName = "Chef Anton's Cajun Seasoning", Category = "Condiments",
            //            UnitPrice = 22.0000M, UnitsInStock = 53 },
            //    new Product{ ProductID = 5, ProductName = "Chef Anton's Gumbo Mix", Category = "Condiments",
            //            UnitPrice = 21.3500M, UnitsInStock = 0 },
            //    new Product{ ProductID = 6, ProductName = "Grandma's Boysenberry Spread", Category = "Condiments",
            //            UnitPrice = 25.0000M, UnitsInStock = 120 },
            //    new Product{ ProductID = 7, ProductName = "Uncle Bob's Organic Dried Pears", Category = "Produce",
            //            UnitPrice = 30.0000M, UnitsInStock = 15 },
            //    new Product{ ProductID = 8, ProductName = "Northwoods Cranberry Sauce", Category = "Condiments",
            //            UnitPrice = 40.0000M, UnitsInStock = 6 },

            //};

            //var res = seq01.Union(seq02);
            //var res=seq01.UnionBy(seq02,x=>x.ProductID);

            // foreach (var item in res)
            // {
            //     Console.WriteLine(item);
            // }


            //Console.WriteLine(ProductList.Any(x=>x.UnitsInStock==0));
            //Console.WriteLine(ProductList.All(x=>x.UnitsInStock==0));


            //List<string> words =new List<string>() {"ten","twenty", "thirty", "forty"};
            //List<int> numbers =new List<int>() { 10, 20, 30, 40, 50 };

            //var res = words.Zip(numbers);

            //foreach (var item in res)
            //{
            //    Console.WriteLine($"{item.First} : {item.Second}");
            //}


            //var res = from p in ProductList
            //          group p by p.Category;

            //res=ProductList.GroupBy(p => p.Category);

            //foreach (var item in res)
            //{
            //    Console.WriteLine($"{item.Key}");
            //    foreach (var product in item)
            //    {
            //        Console.WriteLine(product);
            //        //Console.WriteLine($"  {product.ProductName} : {product.UnitPrice}");
            //    }
            //}




            //var res = from p in ProductList
            //          where p.UnitsInStock > 0
            //          group p by p.Category
            //          into g
            //          where g.Count() > 10
            //          select new
            //          {
            //              category = g.Key,
            //              count = g.Count()
            //          };

            //var res=ProductList.Where(p=>p.UnitsInStock>0).GroupBy(p=>p.Category).Where(g=>g.Count() > 10)
            //    .Select(g => new
            //    {
            //        category = g.Key,
            //        count = g.Count()
            //    });

            //foreach (var item in res)
            //{
            //    Console.WriteLine($"{item.category} : {item.count}");

            //}


            // var res = ProductList.Where(x => x.UnitsInStock > 0).Take(3);

            //var res = ProductList.Where(x => x.UnitsInStock > 0).Skip(5);
            // res = ProductList.Where(x => x.UnitsInStock > 0).SkipLast(5);

            //foreach (var item in res)
            //{
            //    Console.WriteLine(item);
            //}



            //int PageSize = 10;
            //int PageNumber = 4;

            //var res = ProductList.Where(x => x.UnitsInStock > 0).Skip((PageNumber - 1) * PageSize).Take(PageSize);

            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //// var res = numbers.TakeWhile((x, i) => x > i);

            //var res = numbers.SkipWhile(x => x % 3 != 0);

            //foreach (var item in res)
            //{
            //    Console.WriteLine(item);
            //}


            // var names = new List<string> { "Ahmed", "Mahmoud", "shahd", "Nadia", "Kareem" };
            //var res = from n in names
            //          select Regex.Replace(n, "[aeiouAEIOU]", string.Empty)
            //          into NoVowel
            //          where NoVowel.Length > 0
            //          select NoVowel;


            //var res=from n in names
            //        let NoVowel= Regex.Replace(n, "[aeiouAEIOU]","")
            //        where NoVowel.Length>0
            //        select NoVowel;

            //foreach (var n in res)
            //{
            //    Console.WriteLine(n);
            //}


            #region assignment 2

            #region Element operators

            //1

            //var res=ProductList.Where(x=>x.UnitsInStock == 0).FirstOrDefault();

            //var  res =( from p in ProductList
            //       where p.UnitsInStock == 0
            //       select p).FirstOrDefault();

            // Console.WriteLine(res);



            //2
            // var res = ProductList.Where(x => x.UnitPrice > 1000).FirstOrDefault();


            //var res = (from p in ProductList
            //           where p.UnitPrice > 1000
            //           select p).FirstOrDefault();

            //Console.WriteLine(res);



            //3
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var res = Arr.Where(x => x > 5).ElementAtOrDefault(1);

            //Console.WriteLine(res);



            #endregion

            #region Aggregate Operators


            //1

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var res = Arr.Count(x => x % 2 == 1);
            //var res=(from i in Arr
            //        where i%2==1
            //        select i).Count();

            //Console.WriteLine(res);


            //2

            //var res = CustomerList.Select( x=> new {x.CustomerName ,count= x.Orders.Count()});

            //var res=from p in CustomerList
            //        select new
            //        {
            //            CustomerName = p.CustomerName,
            //            count = p.Orders.Count()
            //        };

            //foreach (var item in res)
            //{
            //    Console.WriteLine($"{item.CustomerName}::{item.count}");
            //}


            //3
            //var res = ProductList.GroupBy(x=>x.Category);

            //var res = from p in ProductList
            //          group p by p.Category into g
            //          select new
            //          {
            //              key = g.Key,
            //              count = g.Count()
            //          };

            //foreach (var item in res)
            //{
            //    Console.WriteLine($"{item.key}::{item.count}");
            //}

            //foreach (var item in res)
            //{
            //    Console.WriteLine($"{item.Key}::{item.Count()}");
            //}




            //4
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var res = Arr.Count();
            //Console.WriteLine(res);



            //5
            //var res = ProductList.GroupBy(x => x.Category).Select(x => new { category = x.Key, sum = x.Sum(p => p.UnitsInStock) });

            //var res = from p in ProductList
            //          group p by p.Category
            //        into g
            //          select new
            //          {
            //              category = g.Key,
            //              sum = g.Sum(p => p.UnitsInStock)
            //          };


            //foreach (var item in res)
            //{
            //    Console.WriteLine($"{item.category}::{item.sum}");
            //}



            //6

            // var res=ProductList.GroupBy(x=>x.Category).Select(g => g.MinBy(p => p.UnitPrice));

            //var res = from p in ProductList
            //          group p by p.Category
            //        into g
            //          select g.MinBy(x => x.UnitPrice);


            //foreach (var item in res)
            //{
            //    Console.WriteLine($"{item.Category}::{item.UnitPrice}");

            //}



            //7

            //var res = from p in ProductList
            //           group p by p.Category
            //          into g
            //          let minPrice = g.MinBy(x => x.UnitPrice)
            //          select minPrice;


            //foreach (var item in res)
            //{
            //    Console.WriteLine($"{item.Category}::{item.UnitPrice}");

            //}



            //8

            // var res = ProductList.GroupBy(x => x.Category).Select(g => new { Key = g.Key, minprice = g.MaxBy(c => c.UnitPrice).UnitPrice });

            //foreach (var item in res)
            // {
            //     Console.WriteLine($"{item.Key}::{item.minprice}");
            // }


            //9
            //var res = ProductList.GroupBy(x => x.Category).Select(g => new { Key = g.Key, minprice = g.Average(c => c.UnitPrice) });

            //foreach (var item in res)
            //{
            //    Console.WriteLine($"{item.Key}::{item.minprice}");
            //}












            #endregion



            #region Set Operators

            //1
            //var res = ProductList.Select(x=>x.Category).Distinct();

            //foreach(var item in res)
            //{
            //    Console.WriteLine(item);
            //}

            //2

            //var seq01 = ProductList.Select(x => x.ProductName[0]).Distinct();
            //var seq02 = CustomerList.Select(x => x.CustomerName[0]).Distinct();

            //var res=seq01.Union(seq02);

            //foreach(var item in res)
            //{
            //    Console.WriteLine(item);
            //}


            //3

            //var seq01 = ProductList.Select(x => x.ProductName[0]).Distinct();
            //var seq02 = CustomerList.Select(x => x.CustomerName[0]).Distinct();

            //var res = seq01.Except(seq02);

            //foreach (var item in res)
            //{
            //    Console.WriteLine(item);
            //}

            //4

            //var seq01 = ProductList.Select(x => x.ProductName.Substring(0,3)).Distinct();
            //var seq02 = CustomerList.Select(x => x.CustomerName.Substring(0,3)).Distinct();

            //var res = seq01.Concat(seq02);

            //foreach (var item in res)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion



            #region Partitioning Operators

            //1
            //var res = CustomerList.Where(x => x.Region == "Washington").SelectMany(x=>x.Orders).Take(3);

            //foreach(var item in res)
            //{
            //    Console.WriteLine(item);
            //}


            //2

            //var res = CustomerList.Where(x => x.Region == "Washington").SelectMany(x => x.Orders).Skip(2);

            //foreach (var item in res)
            //{
            //    Console.WriteLine(item);
            //}

            //3

            // int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var res = numbers.TakeWhile((x, i) => x > i);

            //foreach (var item in res)
            //{
            //    Console.WriteLine(item);
            //}


            //4


            //var res = numbers.SkipWhile(x => x % 3 != 0);

            //foreach (var item in res)
            //{
            //    Console.WriteLine(item);
            //}

            //5


            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var res = numbers.SkipWhile((x, i) => x > i);

            //foreach (var item in res)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion



            #region Quantifiers

            //1

            //var res=ProductList.GroupBy(x=>x.Category).Where(d=>d.Any(c=>c.UnitsInStock==0));

            //foreach(var item in res)
            //{
            //    Console.WriteLine($"{item.Key} has products with zero stock");
            //}

            //2
            //var res = ProductList.GroupBy(x => x.Category).Where(d => d.All(c => c.UnitsInStock > 0));

            //foreach (var item in res)
            //{
            //    Console.WriteLine($"{item.Key} has products without zero stock");
            //}


            #endregion



            #region Grouping Operators

            //List<int> numbers = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };

            //var res = numbers.GroupBy(x => x % 5);

            //foreach (var item in res)
            //{
            //    Console.WriteLine($"Group Key: {item.Key}");
            //    foreach (var number in item)
            //    {
            //        Console.WriteLine($"  {number}");
            //    }
            //}

            #endregion

            #endregion


            var res = ProductList.Where(x => x.UnitPrice < 100);

            foreach (var item in res)
            {
                Console.WriteLine(item);
            }







        }
    }
}
