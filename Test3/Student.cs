using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test3

    {
        internal class Student
        {
            public void displaydict()
            {

                Dictionary<int, string> d1 = new Dictionary<int, string>();

                //add key:value using add method
                d1.Add(1, "abc");
                d1.Add(2, "xyz");
                d1.Add(3, "pqr");
            

                Console.WriteLine("\n");

                Console.WriteLine("dictionary after adding : " + String.Join("\t", d1.Select(kv => kv.Key + "=" + kv.Value)));

                Console.WriteLine("\n");
                //remove data from list
                d1.Remove(1);
                
                Console.WriteLine("dictionary after remove op : " + String.Join("\t", d1.Select(kv => kv.Key + "=" + kv.Value)));
                Console.WriteLine("\n");

                //ContainsValue: Checks if a value exists in the hashtable.
                Console.WriteLine("contain pqr:: " + d1.ContainsValue("pqr"));
                Console.WriteLine("\n");

            }
        }
    }


