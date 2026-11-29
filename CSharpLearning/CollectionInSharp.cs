
using System;
using System.Collections;

namespace CSharpLearning
{
    class CollectionInSharp
    {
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

            //ArrayList arrayList = new ArrayList();
            //arrayList.Add()
        }
    }
}
