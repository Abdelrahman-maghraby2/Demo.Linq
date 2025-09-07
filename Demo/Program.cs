using System.Collections.Frozen;
using System.ComponentModel.DataAnnotations;
//using Data;
using Demo.Anonymous_Type;
using Demo.Data;
using Demo.Extenstittion_Method;
//using Demo.Data;

namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region implicity local var
            #region var
            ////string name = "John Doe";
            //var data ="ahmed";
            ////data = 10; invalid
            //data = "ali";
            ////var x = null;// invalid

            #endregion
            #region dynamic
            //dynamic data = "ahmed";
            //data = 10;
            //data = true;
            //data = null;
            //Console.WriteLine(data);
            #endregion
            #endregion

            #region extetion method
            //int number = 12345;
            //int res_reversed=Int_EXTENSTIONS.Reverser(number);
            //res_reversed=number.Reverser();
            //Console.WriteLine(number);
            //Console.WriteLine(res_reversed);
            #endregion

            #region anonymous type
            ////Employee employee01 =new Employee() { Id = 1, Name = "ahmed", Salary = 5000 };
            ////Console.WriteLine(employee01.Salary);
            ////object emp_obj = new Employee() { Id = 2, Name = "ali", Salary = 6000 };
            ////Console.WriteLine(emp_obj.Salary);

            //var employee01 = new { Id = 10, Name = "mona", Salary = 5000 };
            ////Console.WriteLine(employee01.Name);
            ////Console.WriteLine(employee01.GetType().Name);

            ////var employee02 = new { Id =employee01.Id, Name = "ahmed", Salary = employee01.Salary };
            ////Console.WriteLine(employee02);
            ////Console.WriteLine(employee02.Name);
            ////Console.WriteLine(employee02.GetType().Name);
            ////var employee03 = employee01 with {Name="ahmed" };
            //// Console.WriteLine(employee03);
            ////Console.WriteLine(employee03.Name);
            ////Console.WriteLine(employee03.GetType().Name);

            //var employee04 = new {id =20, Name="salma", Salary=1000 };
            //Console.WriteLine(employee04);
            //Console.WriteLine(employee04.Name);
            //Console.WriteLine(employee04.GetType().Name);

            //var employee05 = new { Id = 20,Salary=1000 ,Name = "amr" };
            //Console.WriteLine(employee05);
            //Console.WriteLine(employee05.Name);
            //Console.WriteLine(employee05.GetType().Name);
            #endregion

            #region what is LINQ
            //List<int> numbers = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //var evennumbers= numbers.Where(n => n % 2 == 0).ToList();

            //foreach (var item in evennumbers)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region linq syntax
            //List<int> numbers = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            #region mthod syntax
            ////1 method syntax

            //var enumnum = Enumerable.Where(numbers, n => n % 2 == 0).ToList();
            //foreach (var item in enumnum)
            //    Console.WriteLine(item);
            //var evennubers = numbers.Where(n => n % 2 == 0);
            //foreach (var item in enumnum)
            //    Console.WriteLine(item); 
            #endregion

            #region query
            //var evennum= from n in numbers
            //             where n%2==0
            //             select n;
            //Console.WriteLine();
            //foreach (var item in evennum)
            //    Console.WriteLine(item);



            #endregion
            #endregion

            #region linq exections
            //List<int> numbers = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            //var evennum = numbers.Where(n => n % 2 == 0).ToList();
            //numbers.AddRange(11, 12, 13);

            //foreach (var item in evennum)
            //    Console.WriteLine(item);

            #endregion

            #region data setup
            //Console.WriteLine(ListGenerator.ProductList[5]);

            //Console.WriteLine(ListGenerator.CustomerList[0]);

            //Product? product = ListGenerator.ProductList?[0];
            //Console.WriteLine(product);

            //Customer? customer=ListGenerator.CustomerList?[0];
            //Console.WriteLine(customer);
            #endregion

            #region filterations operations

            #region out of stock
            //var res =ListGenerator.ProductList.where(propa=>propa.outofstock==0);
            //var res = ListGenerator.ProductList.Where((p, i) => i < 10 && p.UnitsInStock == 0);


            //res = from p in ProductList
            //    where p.outofstock()

            //    select p;
            #endregion

            #region IN STOCK
            //var res = ListGenerator.ProductList.Where(p => p.UnitsInStock>0 && p.Category == "Meat/Poultry");

            //var res =from p in ListGenerator.ProductList
            //        where p.UnitsInStock>0 && p.Category == "Meat/Poultry"
            //        select p;


            #endregion
            #endregion


            #region projections
            #region select and select many
            //var res = List.Generator.ProductList.Select(p=>p.ProductName);
            //var res =from p in ListGenerator.ProductList
            //          select p.ProductName;


            //var res = ListGenerator.CustomerList.Select(p=>p.CustomerName);

            //var Res = from c in ListGenerator.CustomerList
            //          select c.CustomerName; 

            //var Res = ListGenerator.CustomerList.SelectMany(c=>c.Orders);
            //foreach (var item in Res)
            //    Console.WriteLine(item);

            //var res = ListGenerator.ProductList.Select(p => new {p.ProductName,p.ProductID });

            //var res = from p in ListGenerator.ProductList
            //          select new { p.ProductName, p.ProductID };
            //foreach (var item in res)
            //    Console.WriteLine(item);

            //var result = ListGenerator.ProductList.Where(p => p.UnitsInStock > 0).Select(p => new {Id=p.ProductID, Categroy=p.Category,Name=p.ProductName ,OldPrice=p.UnitPrice,Price=p.UnitPrice-(p.UnitPrice*0.1m) });
            //foreach (var item in result)
            //    Console.WriteLine(item);

            //var res = ListGenerator.ProductList.Where(p => p.UnitsInStock > 0)
            //                                        .Select((p,i)=>new {Index=i,Name=p.ProductName });
            //foreach (var item in res)
            //    Console.WriteLine(item);
            #endregion
            #endregion

            #region Ording Operator

            //var res = ListGenerator.ProductList.OrderBy(p=>p.UnitPrice);
            //var res = ListGenerator.ProductList.OrderByDescending(p=>p.UnitPrice);
            //var res =ListGenerator.ProductList.OrderBy(p => p.UnitPrice).ThenBy(p => p.UnitsInStock);
            //foreach (var i in res)
            //    Console.WriteLine(i);
            #endregion

            #region Element Operator
            //var res = ListGenerator.ProductList.First();
            //var res = ListGenerator.ProductList.FirstOrDefault(p=>p.UnitsInStock==0);
            //Console.WriteLine(res);
            //var res = ListGenerator.ProductList.Last();
            // res = ListGenerator.ProductList.LastOrDefault();
            //var res = ListGenerator.ProductList.ElementAt(0);
            // res = ListGenerator.ProductList.ElementAtOrDefault(0);
            //Console.WriteLine(res);
            //var res = ListGenerator.ProductList.Single();
            // res = ListGenerator.ProductList.SingleOrDefault();
            //Console.WriteLine(res.ProductID);
            #endregion
            #region aggregate
            //var res = ListGenerator.ProductList.Max();
            //var res = ListGenerator.ProductList.Max(p=>p.UnitPrice);
            //var maxlen = ListGenerator.ProductList.Max(p => p.ProductName.Length);
            //var res= (from p in ListGenerator.ProductList
            //         where p.ProductName.Length==maxlen
            //         select p).FirstOrDefault();    
            //Console.WriteLine(res); 
            //var res = ListGenerator.ProductList.Min(p => p.UnitPrice);
            //res = ListGenerator.ProductList.Sum(p => p.UnitPrice);        
            //string[] names = { "ahmed", "ali", "mona" };
            //var res = names.Aggregate((str01, str02) => $"{str01} {str02}");
            //Console.WriteLine(res);

            #endregion
        }
    }
}
