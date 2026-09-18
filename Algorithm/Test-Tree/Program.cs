using System;
using System.Collections.Generic;

namespace Test_Tree
{
    internal class Program
    {

       public class Node<T>
        {
            public T value { get; set; }
            public Node<T> Left { get; set; }
            public Node<T> Right { get; set; }


            public Node(T value)
            {
                this.value = value;
                Left = null;
                Right = null;


            }


        }

        public class Tree<T>
        {
            public Node<T> Root { get; set; }

            public Tree()
            {
                Root = null;
        
            }

            public  void Insert(T value)
            {
                var newNode = new Node<T>(value);

                
                if(Root== null)
                {
                    Root = newNode;
                    return;
                   
                    
                }
                Queue<Node<T>> queue = new Queue<Node<T>>(); 

                queue.Enqueue(Root);

                while(queue.Count>0)
                {

                    var current = queue.Dequeue();

                    if(current.Left==null)
                    {
                        current.Left = newNode;
                        break;
                        
                    }
                    else
                    {
                        queue.Enqueue(current.Left);
                        
                    
                    }

                    if (current.Right == null)
                    {
                        current.Right = newNode;
                        break;
                        
                    }
                    else
                    {
                        queue.Enqueue(current.Right);
                       

                    }

                }

            }

            public   void PrintTree()
            {
                PrintTree(Root, 0);
                Console.WriteLine();
            }

            public void PrintTree(Node<T> root, int space)
            {
                if (root == null) return;

                int Count = 4;           
                space += Count;

                // 1) Afficher la branche droite (en haut)
                PrintTree(root.Right, space);

                // 2) Afficher le nœud courant avec indentation
               
                Console.WriteLine(new string(' ', space- Count) + root.value);

                // 3) Afficher la branche gauche (en bas)
                PrintTree(root.Left, space);
            }


            public void InOrder(Node<T> node)
            {

                
                if (node!=null)
                {
                    InOrder(node.Left);
                    Console.Write(node.value + " -> ");
                   
                    InOrder(node.Right);

                }


            }

           public void InOrder()
            {

                InOrder(Root);
                Console.WriteLine();

            }




        }



        static void Main(string[] args)
        {

            Tree <int>  root= new Tree<int>();
            root.Insert(5);
            root.Insert(3);
            root.Insert(8);
            root.Insert(1);
            root.Insert(4);
            root.Insert(6);
            root.Insert(9);

            root.PrintTree();

            Console.WriteLine("In order: ");

            root.InOrder();

            Console.ReadKey();
        }
    }
}
