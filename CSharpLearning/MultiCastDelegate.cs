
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
