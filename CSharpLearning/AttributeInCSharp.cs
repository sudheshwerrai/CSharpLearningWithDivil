using System;
using System.Linq;
using System.Reflection;

namespace CustomerAttributes
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class | AttributeTargets.Property)]
    class SampleAttribute : Attribute
    {
        public string Name { get; set; }
        public double Version { get; set; }
    }


    [Sample(Name = "Any Name", Version = 1.0)]
    class Test
    {
        [Sample(Name = "Any Name", Version = 1.0)]
        public int MyProperty { get; set; }


        [Sample(Name = "Any Name", Version = 1.0)]
        public int MyMethod()
        {
            return MyProperty;
        }
    }

    class NoAttribute
    {
        public void HelloMessage()
        {
        }
    }

    internal class MyClass
    {                
        static void Main()
        {            
            var types = from t in Assembly.GetExecutingAssembly().GetTypes()
                        where t.GetCustomAttributes<SampleAttribute>().Count() > 0
                        select t;

            foreach (var t in types)
            {
                Console.WriteLine(t);
                foreach (var a in t.GetProperties())
                {
                    Console.WriteLine(a);
                }

                foreach (var b in t.GetMethods())
                {
                    Console.WriteLine(b);
                }
            }

            Console.ReadKey();
        }
    }

}



//using System;
//using System.Collections.Generic;

//namespace AttributesInCSharp
//{
//    //Attributed:-Attributes provide additional
//    //information about the code that can be used
//    //at runtime or during compilation. We can
//    //apply the attribute on such as classes, methods, properties,
//    //assemblies,etc.

//    //Pre-Define Attritube in C#
//    //1. [Obsolete]
//    //2. [Serializable]
//    //3. [NonSerialized]
//    //4. [AttributeUsage]
//    //5. [DllImport],etc.

//    class Calculation
//    {
//        [Obsolete("Use AddNumbers int the place of AddTwoNumber")]
//        public static int AddTwoNumber(int firstNumber, int secondNumber)
//        {
//            return firstNumber + secondNumber;
//        }
//        public static int AddNumbers(List<int> numbers)
//        {
//            int sum = 0;
//            foreach (int number in numbers)
//            {
//                sum += number;
//            }
//            return sum;
//        }
//    }
//    class AttributeDemo
//    {
//        static void Main()
//        {
//            Console.WriteLine(Calculation.AddTwoNumber(20, 10));
//            Console.WriteLine(Calculation.AddNumbers(new List<int>() { 1, 2, 3, 4 })); 
//        }
//    }
//}