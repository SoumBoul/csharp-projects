using System;
using System.Collections.Generic;


namespace sorting
{
    internal class Program
    {
        public static void Sentence(string name)
        {
            int counter = 0;
            int n=0 ;

      

            char l = name[n];
            
            while (n < name.Length)
            {
                char line = name[n];
                
                if(l== line)
                {
                    counter++;
                   
                }
                n++;



            }
            
          
           

            Console.WriteLine(l + "=> " + counter);
        }


    
           
        static void Main()
        {
            Sentence("SoumiaS");



        }

    }
}
