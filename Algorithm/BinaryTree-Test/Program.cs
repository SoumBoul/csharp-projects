using System;
using System.Collections.Generic;
using System.IO;


class Program
{
    public int MiddelOfQueue(Queue<int> queue)
    {
        List<int> list = new List<int>(queue);

        int i = 0;
        for (; i < list.Count; i++)
        {
            if (!list.RemoveAt(i) && list.RemoveAt(i - 1))
            {
                return i;
            }
        }
        return list[i];


    }


    static void Main()
    {
        Queue<int> queue = new Queue<int>(new[] { 1, 2, 3, 4, 5 });

        int num = MiddelOfQueue(queue);

        Console.WriteLine($"the middle of a queue is:{num} ");

        Console.ReadKey();


    }
}

