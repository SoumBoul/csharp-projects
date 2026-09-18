using System;
using System.Collections.Generic;
using System.ComponentModel.Design.Serialization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_PreOrder_PostOrder_InOrder_tree
{
    public class Node<T>
    {
        public int[] Array = { 5, 3, 8, 1, 4, 6, 9 };
        public T value { get; set; }
        public Node<T> left { get; set; }
        public Node<T> Right { get; set; }


        public Node(T value)
        {
            this.value = value;
            this.left = null;
            this.Right = null;

        }


    }
    public class TreeNode<T>
    {
        public Node<T> Root { get; set; }
        public TreeNode(Node<T> root)
        {
            root = null;
        }

        public void PreOrder(T node, string space = " ")
        {

          
                var NewNode = new Node<T>(node);
                if (Root == null)
                {
                    Root = NewNode;
                }


            
        }


    }

    internal class Program
    {
     
       

        static void Main(string[] args)
        {





        }
    }
}
