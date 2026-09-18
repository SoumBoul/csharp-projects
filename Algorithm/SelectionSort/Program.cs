using System;
using System.Runtime.InteropServices;

namespace Cours23_Algorithm
{
    internal class Program
    {
        public static int nombrePeruptionSWAP = 0;
        public static void selectionSort(int[] arr)
        {
            //[29, 10, 14, 37, 13]


            for (int i = 0; i < arr.Length - 1; i++)
            {
                int min = arr[i];
                for (int j = 0; j < arr.Length - 1; j++)
                {
                    if (arr[i] <= min)
                    {
                        min = arr[i];

                    }


                }


                // Console.WriteLine("\n");


            }

        }
        static void Main(string[] args)
        {

            int[] arr = new[] { 29, 10, 14, 37, 13 };

            selectionSort(arr);

            foreach (int i in arr)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine("\nNumber of swap is:" + nombrePeruptionSWAP + "\n");

        }
    }
}
