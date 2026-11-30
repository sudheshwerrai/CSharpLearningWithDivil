
using System;
using System.Collections;
using System.Collections.Generic;

namespace CSharpLearning
{
    class CollectionInSharp
    {

        //static bool IsNumberFound(int number)
        //{
        //    if (number > 10)
        //        return true;
        //    return false;
        //}

        //Predicate<int> IsNumberFound = number => number > 10;

        //static Predicate<bool> IsNumberFound(int number)
        //{
        //    return number > 10;
        //}

        static Predicate<int> IsNumberFound = delegate (int number)
         {
             return number > 10;
         };
        static void Main()
        {
            //1,2,3
            int a = 1, b = 2, c = 3;

            //1,2,3,....10 - Data Type & Size is already defined.
            int[] numbers = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            //Collection
            //1-Non-Generic Collection - System.Collections; - Data Type & Size is not defined then use this.
            //2-Generic Collection - System.Collections.Generic; - Data Type is defined but size is not define use this.

            //1,2,3,......., - Datat Type defined but size not defined. - Generic

            //1,"David",true,3000.39,......., Data type & Size not defined. - Non-Generic

            //1-Non-Generic Collection Types:
            //A-ArrayList, B-SortedList, C-HashTable, D-Stack E-Queue

            //2-Generic Collection Types:
            //A-List<T>, B-SortedList<Tkey,Tvalue>, C-Dictionary<Tkey,Tvalue>, D- HashSet<T>, E-Stack<T>, F-Queue<T>

            //1-Non-Generic Collection
            //A-ArrayList

            var arrayList = new ArrayList();
            //Console.WriteLine(arrayList.Capacity);
            arrayList.Add(1);
            arrayList.Add(10.3);
            arrayList.Add("Divin");
            arrayList.Add(true);
            arrayList.Add("T");
            arrayList.TrimToSize();
            //Console.WriteLine(arrayList.Capacity);
            //arrayList.Add("T");
            //Console.WriteLine(arrayList.Capacity);


            ArrayList newArrayList = new ArrayList();
            newArrayList.Add(1000);
            newArrayList.Add(10);
            newArrayList.Add(100);
            newArrayList.Add(1000);
            //arrayList.AddRange(newArrayList);
            arrayList.InsertRange(0, newArrayList);
            //Console.WriteLine(arrayList.IndexOf(1));
            //arrayList.Clear();
            //Console.WriteLine(arrayList.Contains(10000));
            //arrayList.Insert(0, 100000);
            //Console.WriteLine(arrayList.LastIndexOf(1000)); 
            //arrayList.Remove(1000);
            //int lastIndex = arrayList.LastIndexOf(1000);
            //arrayList.RemoveAt(3);
            //arrayList.RemoveRange(0, 4);
            //arrayList.Reverse();
            //int value = (int)arrayList[3];
            //Console.WriteLine(value); 
            //Console.WriteLine("----------------------");
            //foreach (var item in arrayList)
            //{
            //    Console.WriteLine(item);
            //}

            //B - SortedList,
            SortedList sortedList = new SortedList();
            //Console.WriteLine(arrayList.Capacity);

            //Key 
            //1-Key should be not null.-Done
            //2-Key should not be duplicate

            //Sorted List
            //Key must be of same data type.

            sortedList.Add(1111, "One");
            sortedList.Add(1, 1);
            sortedList.Add(11, "One");
            sortedList.Add(111, null);
            sortedList.Add(11111, "");

            //Console.WriteLine(sortedList[1111]);
            //Console.WriteLine("-------------------");
            //foreach (var key in sortedList.Keys)
            //{
            //    Console.WriteLine("Key:"+key +" Value:" + sortedList[key] );
            //}

            //foreach (DictionaryEntry keyValue in sortedList)
            //{
            //    Console.WriteLine("Key:" + keyValue.Key + " Value:" + keyValue.Value);
            //}

            //foreach (var value in sortedList.Values)
            //{
            //    Console.WriteLine(" Value:" + value);
            //}


            //C - HashTable
            Hashtable hasTables = new Hashtable();
            hasTables.Add(1, "One");
            hasTables.Add("One", 1);
            hasTables.Add("Two", 2);
            hasTables.Add(2, "Two");

            //foreach (DictionaryEntry keyValue in hasTables)
            //{
            //    Console.WriteLine("Key is:"+keyValue.Key +" Value is:"+keyValue.Value);
            //}


            //D - Stack -LIFO - Last In First Out
            Stack stackList = new Stack();
            stackList.Push(1);
            stackList.Push("One");
            stackList.Push(2);
            stackList.Push("Two");

            //Console.WriteLine(stackList.Peek());
            //Console.WriteLine("--------------------");
            //Console.WriteLine(stackList.Pop());
            //Console.WriteLine("--------------------");
            //foreach (var item in stackList)
            //{
            //    Console.WriteLine(item);
            //}

            //D - Queue - FIFO - First In First Out
            Queue queueList = new Queue();
            queueList.Enqueue(1);
            queueList.Enqueue("One");
            queueList.Enqueue(2);
            queueList.Enqueue("Two");

            //Console.WriteLine(queueList.Peek());
            //Console.WriteLine("--------------------");
            //Console.WriteLine(queueList.Dequeue());
            //Console.WriteLine("--------------------");
            //foreach (var item in queueList)
            //{
            //    Console.WriteLine(item);
            //}


            //2-Generic Collection Types:
            //A-List<T>

            var listOfNumbers = new List<int>();
            listOfNumbers.Add(1);
            listOfNumbers.Add(11);
            listOfNumbers.Add(111);
            listOfNumbers.Add(1111);

            //foreach (var item in listOfNumbers)
            //{
            //    Console.WriteLine(item);
            //}

            //Console.WriteLine(listOfNumbers.Find(IsNumberFound));

            //B-SortedList<T>
            SortedList<int, string> sortedListValues = new SortedList<int, string>();
            sortedListValues.Add(5, "Five");
            sortedListValues.Add(1, "One");
            sortedListValues.Add(6, "Six");
            sortedListValues.Add(3, "Three");

            //foreach (KeyValuePair<int,string> keyValue in sortedListValues)
            //{
            //    Console.WriteLine("Key is:"+keyValue.Key +" Value is:"+keyValue.Value);
            //}

            //foreach (var key in sortedListValues.Keys)
            //{
            //    Console.WriteLine("Key is:" + key+ " Value is:" + sortedListValues[key]);
            //}

            //foreach (var value in sortedListValues.Values)
            //{
            //    Console.WriteLine("Value is:" + value);
            //}

            //C-HashSet<T>

            HashSet<int> hashList = new HashSet<int>();
            hashList.Add(1);
            hashList.Add(1);
            hashList.Add(11);
            hashList.Add(11);
            hashList.Add(111);
            //foreach (var item in hashList)
            //{
            //    Console.WriteLine(item);
            //}

            //D-Stack<T> - LIFO
            //E-Queue<T> - FIFO
        }
    }
}
