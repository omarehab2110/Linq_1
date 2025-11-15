using DemoG01.Data;
using System.Collections;
using System.Runtime.Intrinsics.Arm;
using System.Threading;
using static DemoG01.Data.ListGenerator;


namespace DemoG01
{
	internal class Program
    {
        static void Main(string[] args)
        {
            //
            //Note: Use ListGenerators.cs & Customers.xml
            //

            //q1
            var outOfStockProducts = ProductList?.Where(p=>p.UnitsInStock==0).ToList();
            //foreach (var product in outOfStockProducts )
            //  {
            //    Console.WriteLine(product);
            //  }







            //q2
            var inStockandCostLessThan3 = ProductList?.Where(p => p.UnitsInStock >0 && p.UnitPrice> 3).ToList();









            //q3
            string[] Arr = {"zero", "one", "two", "three", "four",
                "five", "six", "seven", "eight", "nine"};

            int[] num = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };

            var result = Arr.Zip(num, (word, number) => (word,number));

           var answer=result.Where(item=>item.word.Length<item.number).ToList();
            //foreach (var item in answer)
            //{
            //    Console.WriteLine(item);
            //}











            //
            //  Ordering Operators
            //




            //q1


            var sortedProducts=ProductList?.OrderBy(p=>p.ProductName);
            //foreach (var item in sortedProducts)
            //{
            //    Console.WriteLine(item);
            //}   




            //q2
            String[] str = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };


            var sortedstr = str.OrderBy(s => s.ToLower());
            //foreach (var item in sortedstr)
            //{
            //    Console.WriteLine(item);
            //}





            //q3
            var sortedStockProducts = ProductList?.Where(p=>p.UnitsInStock>0).OrderByDescending(p => p.UnitPrice);
            //foreach (var item in sortedStockProducts)
            //{
            //    Console.WriteLine(item);
            //}









            //q4

            string [] n = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};


            var sortedn = n.OrderByDescending(s => s.Length).ThenBy(s => s);

            //foreach (var item in sortedn)
            //      {
            //          Console.WriteLine(item);
            //      }









            //q5



            var sortedLengthThenChar = str.OrderBy(s =>s.Length).ThenBy(s => s.ToLower());

            //foreach (var item in sortedLengthThenChar)
            //      {
            //          Console.WriteLine(item);
            //}
















            //q6
            var sortedProductsByCategory = ProductList?.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);
            //foreach (var item in sortedProductsByCategory)
            //      {
            //          Console.WriteLine(item);
            //      }











            //q7
            var sortedLengthThenDescChar = str.OrderBy(s => s.Length).ThenByDescending(s => s.ToLower());
            //foreach (var item in sortedLengthThenDescChar)
            //      {
            //          Console.WriteLine(item);
            //      }






            //q8

            var secondElement = n.Where(s => s[1] == 'i').Reverse();
            //foreach (var item in secondElement)
            //      {
            //          Console.WriteLine(item);
            //      }














            //
            //Transformation Operators
            //







            //q1

            var productNames=ProductList?.Select(p => p.ProductName).ToList();
            //foreach (var item in productNames)
            //{
            //    Console.WriteLine(item);
            //}












            //q2
            String[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };


            var producedSeq = words.Select(s => new
            {

                Uppercase = s.ToUpper(),
                Lowercase = s.ToLower(),
              
            }).ToList();

            //foreach (var item in producedSeq)
            //{
            //    Console.WriteLine(item);
            //}





            //q3

            var renamedPrice = ProductList?.Select(p => new
            {
                Price = p.UnitPrice
            });






            //q4
            int [] Arra = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var matches = Arra.Select((Value, Index) => new { Value, Index })
            //              .Where(item => item.Value == item.Index).ToList;
            
            var correctNumber=Arra.Where((Value, Index) => Value == Index).ToList();
            //foreach (var item in Arra)
            //{
            //    if (correctNumber.Contains(item))
            //    {
            //      Console.WriteLine(item+" :"+"True");
            //        continue;
            //    }
            //    Console.WriteLine(item+" :"+"False");

            //}


           








            //q5
            int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            int[] numbersB = { 1, 3, 5, 7, 8 };

            var lessThan = numbersA.SelectMany(a =>
            
            numbersB.Where(b=>a<b).Select(b => new{ A=a ,B=b}));
            //foreach (var element in lessThan)
            //{
            //    Console.WriteLine(element.A+" is less than the "+element.B);
            //}










            //q6
            //var lowValueOrders = OrderList.Where(o => o.OrderTotal < 500.00);







            //q7
           // var recentOrders = OrderList.Where(o => o.OrderDate.Year >= 1998);


            #region Implicitly Typed Local Variable

            #region var 
            //var Data="ahmed" ;//invalid
            //compiler will deteected type at compile time ==> Intallize value

            //Data = 10;//invalid

            //Data = "omar";//valid
            //Data = null;//invalid


            #endregion

            #region Dynamic 

            //dynamic Data="Ali";//Clr will detect type of variable at runtime ,based on last assign value 

            //Data = 100;
            //Data = null;
            //Data = true;


            #endregion




            #endregion



            #region Extension Method
            //int Number = 1234;
            //int Reversednumber = IntExtention.Reverse(Number);
            //Reversednumber = Number.Reverse();
            //Console.WriteLine(Reversednumber);


            #endregion

            #region Anonymous Type 
            //////Employee employee = new Employee() { Id = 1, Name = "Ahmed", Salary = 5000 };
            //var employee01= new { Id = 1, Name = "Ahmed", Salary = 5000 };

            ////Console.WriteLine(employee01.GetType().Name);//<>f__AnonymousType0`3

            //////var employee02 = new {Id=employee01.Id, Name="Mona", Salary=employee01.Salary};
            //////Console.WriteLine(employee01.GetType().Name);//<>f__AnonymousType0`3

            //var employee03 = employee01 with { Name = "Mona",Age=20 };//C#10
            //Console.WriteLine(employee03.GetType().Name);//<>f__AnonymousType0`3

            ////var employee04 = new { id = 20, Name = "salma", Salary = 1000 };
            ////Console.WriteLine(employee04.GetType().Name);

            ////var employee05 = new { Id = 30, Salary = 5000, Name = "Amr" };
            ////Console.WriteLine(employee05.GetType().Name);





            #endregion

            #region What Is LINQ 

            //List<int> Number= new List<int>(10) { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            //var Evennumber = Number.Where(N=>N%2==0).ToList();
            //foreach (var item in Evennumber)
            //	Console.WriteLine(item);

            #endregion

            #region LINQ Syntax 
            //List<int> Number= new List<int>(10) { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //1-method syntax [Fluent]
            ////1-1 => call linq operator as static method 
            //var evennumber = Enumerable.Where(Number, N => N % 2 == 0);

            ////1-2 ==> call linq operator as extention method 
            //evennumber=Number.Where(N => N % 2 == 0);//Recomended 

            //foreach (var item in evennumber)
            //{
            //	Console.WriteLine(item);
            //}




            #region 1. Fluent Syntax - Method Syntax

            #endregion


            #region 2.Query Syntax
            //start  from end select or grouopby

            //select *
            //from Number N
            //where N % 2 == 0

            //var evennumber = from N in Number
            //				 where N % 2 == 0
            //				 select N;

            //foreach (var item in evennumber)
            //	Console.WriteLine(item);




            #endregion


            #endregion

            #region Execution Ways 

            #region Deferred Execution
            //List<int> Number = new List<int>(10) { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            //var evennumber=Number.Where(N => N % 2 == 0);



            #endregion

            #region Immediate Execution
            //var evennumber=Number.Where(N => N % 2 == 0).ToList();
            //Number.AddRange(11, 12, 13, 14, 15, 16);
            //foreach (var item in evennumber)
            //	Console.WriteLine(item);






            #endregion

            #endregion

            #region Setup Data 

            //Product product = ProductList[0];
            //Console.WriteLine(product);

            //Customer customer= CustomerList[0];
            //Console.WriteLine(customer);




            #endregion

            #region Filtration (Restriction) Operators [Where , TypeOf]

            #region Where 

            //var result = ProductList?.Where(p=>p.UnitsInStock>0&&p.UnitPrice>20m);

            //result = from P in ProductList
            //		 where P.UnitsInStock > 0 && P.UnitPrice > 20m
            //		 select P;

            //var result = ProductList?.Where((P,I)=>I<10 && P.ProductName?.Length<=10);
            //var result= ProductList?.OfType<Product02>().Where(p => p.UnitPrice>10);

            #endregion

            #region TypeOf 

            //ArrayList fruite = new ArrayList()
            //{
            //	"Mango",
            //	null,
            //	"Orange",
            //	"Apple",
            //	10,
            //	10.5,
            //	"Banana",
            //	"LemoN"
            //};
            //var Result = fruite.OfType<string>().Where(S=>S.Contains("n",StringComparison.OrdinalIgnoreCase));
            //foreach (var item in Result) Console.WriteLine(item);


            #endregion

            #endregion

            #region Transformation (Projection) Operators [Select , Select Many , Zip]

            #region Select

            //var Result = ProductList?.Select(P => P.ProductName);
            //foreach (var item in Result ?? Enumerable.Empty<object>())
            //	Console.WriteLine(item);

            //var result = ProductList?.Select(p => new { Productid = p.ProductID,  p.ProductName });
            //result = from P in ProductList
            //		 select new
            //		 {
            //			 Productid = P.ProductID,
            //			 P.ProductName
            //		 };

            //var result = ProductList?.Where(P => P.UnitsInStock > 0).Select(p => new
            //{
            //	ID = p.ProductID,
            //	Name = p.ProductName,
            //	oldprice = p.UnitPrice,
            //	newprice = p.UnitPrice - (p.UnitPrice * 0.1m)

            //});

            //result = from p in ProductList
            //		 where p.UnitsInStock > 0
            //		 select new
            //		 {
            //			 ID = p.ProductID,
            //			 Name = p.ProductName,
            //			 oldprice = p.UnitPrice,
            //			 newprice = p.UnitPrice - (p.UnitPrice * 0.1m)
            //		 };

            //var result = ProductList?.Where(P => P.UnitsInStock > 0).Select((P, I) => new
            //{
            //	Serial = I + 1,
            //	Name = P.ProductName
            //});
            //foreach (var item in result ?? Enumerable.Empty<object>())
            //	Console.WriteLine(item);
            #endregion

            #region Select Many
            //List<string> Words = ["Route Academy", "Learn Programming", "Learn C#", "Learn ASP.NET Core"];
            //var result = from word in Words
            //			 from W in word.Split(' ')
            //			 select W;

            //result=Words.SelectMany(P=>P.Split(' '));


            //foreach (var item in result)
            //	Console.WriteLine(item);

            //var Result = CustomerList?.SelectMany(C => C.Orders);

            //Result= from C in CustomerList
            //		from O in C.Orders
            //		select O;

            //var Result = CustomerList?.SelectMany(C => C.Orders,(customer,order)=>(customer.CustomerID,order.OrderID));

            //Result= from C in CustomerList
            //		from o in C.Orders
            //		select (C.CustomerID, o.OrderID);

            //foreach (var item in Result )
            //	Console.WriteLine(item);

            #endregion

            #region Zip 
            //    List<int> Numbers = [1, 2, 3, 4, 5, 6, 7];
            //char[] chars = { 'A', 'B', 'C', 'D', 'E', 'F' };
            //string[] wordes = { "One", "Two", "Three", "Four" };

            ////var Result = Numbers.Zip(chars,(N,C)=>$"Numbers {N} is zipping with letter {C}");
            //    var Result = Numbers.Zip(chars, words);
            //    foreach (var item in Result)
            //    	Console.WriteLine(item);


            #endregion

            #endregion

            #region Sorting (Ordering) Operators
            //var Result = CustomerList?.OrderDescending();

            //var result = CustomerList?.OrderBy(C=>C.CustomerName).ThenByDescending(C=>C.CustomerID);
            //result = from C in CustomerList
            //		 orderby C.CustomerName descending, C.CustomerID  descending
            //		 select C;
            //var result = ProductList.Where(P => P.ProductName?.Length < 10).Reverse();

            //foreach (var item in result )
            //	Console.WriteLine(item);




            #endregion
        }
    }
}
