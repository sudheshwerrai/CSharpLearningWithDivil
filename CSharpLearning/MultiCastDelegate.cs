using System;

namespace CSharpLearning
{   
    //Pre-Define Delegates
    //Funct<T>
    //Action<T>
    //Predicate<T>
    //delegate string DelForGreetingMessage(string name);

    //Predicate<T> Example    
    class DelegateInCSharp
    {
        //bool IsEven(int number)
        //{
        //    return number % 2 == 0;
        //}

        static void Main()
        {
            var obj = new DelegateInCSharp();
            //Predicate<int> objForDel = obj.IsEven;
            //bool result = objForDel.Invoke(19);
            //Console.WriteLine(result?"This number is even":"This number is not even");            

            //Predicate<int> objForDel = (int number) =>
            //{
            //    return number % 2 == 0;
            //};

            //bool result = objForDel.Invoke(19);
            //Console.WriteLine(result ? "This number is even" : "This number is not even");

            Predicate<int> objForDel = (int number) => number % 2 == 0;           
            bool result = objForDel.Invoke(19);
            Console.WriteLine(result ? "This number is even" : "This number is not even");

        }
    }
}

//using System;

//namespace CSharpLearning
//{

//    //Pre-Define Delegates
//    //Funct<T>
//    //Action<T>
//    //Predicate<T>
//    //delegate string DelForGreetingMessage(string name);

//    //Action<T> Example
//    class DelegateInCSharp
//    {
//        //void GreetingMessage(string name)
//        //{
//        //    Console.WriteLine($"Hello, {name}! Good Morning.");
//        //}

//        static void Main()
//        {
//            var obj = new DelegateInCSharp();
//            //Action<string> objOfDel = obj.GreetingMessage;
//            //objOfDel.Invoke("John");  

//            //Action<string> objOfDel = delegate (string name)
//            //{
//            //    Console.WriteLine($"Hello, {name}! Good Morning.");
//            //};
//            //objOfDel.Invoke("John");

//            //Action<string> objOfDel = (string name)=>
//            //{
//            //    Console.WriteLine($"Hello, {name}! Good Morning.");
//            //};
//            //objOfDel.Invoke("John");

//            //Action<string> objOfDel = (string name) => Console.WriteLine($"Hello, {name}! Good Morning.");            
//            //objOfDel.Invoke("John");
//        }
//    }
//}


//using System;

//namespace CSharpLearning
//{

//    //Pre-Define Delegates
//    //Funct<T>
//    //Action<T>
//    //Predicate<T>
//    //delegate string DelForGreetingMessage(string name);

//    //Funct<T> Example
//    class DelegateInCSharp
//    {
//        //string GreetingMessage(string name)
//        //{
//        //    return $"Hello, {name}! Good Morning.";
//        //}       

//        static void Main()
//        {
//            var obj = new DelegateInCSharp();
//            //Func<string, string> objOfDel = obj.GreetingMessage;
//            //string result = objOfDel.Invoke("John");
//            //Console.WriteLine(result);

//            //Func<string, string> objOfDel = delegate (string name)
//            //{
//            //    return $"Hello, {name}! Good Morning.";
//            //};

//            //string result = objOfDel.Invoke("John");
//            //Console.WriteLine(result);

//            //Func<string> objOfDel = delegate ()
//            //{
//            //    return $"Hello, Good Morning.";
//            //};

//            //string result = objOfDel.Invoke();
//            //Console.WriteLine(result);

//            //Func<string, string> objOfDel = (string name) =>
//            //{
//            //    return $"Hello, {name} Good Morning.";
//            //};

//            //string result = objOfDel.Invoke("John");
//            //Console.WriteLine(result);

//            Func<string, string> objOfDel = (string name) => $"Hello, {name} Good Morning.";            

//            string result = objOfDel.Invoke("John");
//            Console.WriteLine(result);
//        }
//    }
//}


//Class Members- field,property, method, constructor, destructor, event
//using System;
//namespace CSharpLearning
//{

//    // Publisher
//    class Order
//    {
//        public event EventHandler<string> OrderPlaced;

//        public void PlaceOrder(string productName)
//        {
//            Console.WriteLine($"\nOrder placed successfully: {productName}");

//            // Raise the event
//            OrderPlaced?.Invoke(this, productName);
//        }
//    }

//    // Subscriber 1
//    class Customer
//    {
//        public void SendConfirmation(object sender, string productName)
//        {
//            Console.WriteLine($"Customer: Your order for {productName} is confirmed.");
//        }
//    }

//    // Subscriber 2
//    class Warehouse
//    {
//        public void PrepareProduct(object sender, string productName)
//        {
//            Console.WriteLine($"Warehouse: Preparing {productName} for delivery.");
//        }
//    }

//    // Subscriber 3
//    class Admin
//    {
//        public void NotifyAdmin(object sender, string productName)
//        {
//            Console.WriteLine($"Admin: A new order received for {productName}.");
//        }
//    }

//    // Main Program
//    class Program
//    {
//        static void Main()
//        {
//            // Publisher
//            Order order = new Order();

//            // Subscribers
//            Customer customer = new Customer();
//            Warehouse warehouse = new Warehouse();
//            Admin admin = new Admin();

//            // Subscribe to the event
//            order.OrderPlaced += customer.SendConfirmation;
//            order.OrderPlaced += warehouse.PrepareProduct;
//            order.OrderPlaced += admin.NotifyAdmin;

//            // Place order
//            order.PlaceOrder("Laptop");

//            Console.ReadLine();
//        }
//    }

//}

//using System;

//namespace CSharpLearning
//{
//    delegate void MultiCastDel();
//    class MultiCastDelegate
//    {
//        void FirstMethod()
//        {
//            Console.WriteLine("First Method");
//        }
//        void SecondMethod()
//        {
//            Console.WriteLine("Second Method");
//        }

//        void ThirdMethod()
//        {
//            Console.WriteLine("Third Method");
//        }
//        static void Main()
//        {
//            var obj = new MultiCastDelegate();
//            MultiCastDel multiDel = new MultiCastDel(obj.FirstMethod);
//            multiDel -= obj.SecondMethod;
//            multiDel += obj.ThirdMethod;

//            //obj.FirstMethod();
//            //obj.SecondMethod();
//            //obj.ThirdMethod();

//            multiDel();
//            Console.WriteLine("--------------------");

//            //obj.FirstMethod();
//            //obj.SecondMethod();
//            //obj.ThirdMethod();

//            multiDel();

//            Console.WriteLine("--------------------");
//            //obj.FirstMethod();
//            //obj.SecondMethod();
//            //obj.ThirdMethod();

//            multiDel();

//            //Pre-Define Delegates
//            //Funct<T>
//            //Action<T>
//            //Predicate<T>
//        }
//    }
//}
