
using System;

namespace CSharpLearning
{
    delegate void DelForFirstMethod(string value);
    delegate string DelForSecondMethod();
    class DelegateInCSharp
    {
        static void FirstMethod(string message)
        {
            Console.WriteLine("First Method");
        }

        string SecondMethod()
        {
            return "Second Method";
        }
        static void Main()
        {
            var obj = new DelegateInCSharp();
            // DelForFirstMethod objDel = new DelForFirstMethod(FirstMethod);
            DelForSecondMethod objSecondDel = new DelForSecondMethod(obj.SecondMethod);
            //objDel("");
            //objDel.Invoke("");
            string result = objSecondDel();
            Console.WriteLine(result);
            //obj.FirstMethod();
            //obj.SecondMethod();
        }
    }
}
