using System;
using System.Collections.Generic;

public class Node<T>
{
    public T Value;
    public Node<T> Left;
    public Node<T> Right;

    public Node(T value) => Value = value;
}

public static class BinaryTree
{
    // Parcours en ordre (gauche, racine, droite)
    public static IEnumerable<T> InOrder<T>(Node<T> root)
    {
        if (root == null) yield break;

        foreach (var v in InOrder(root.Left)) yield return v;
        yield return root.Value;
        foreach (var v in InOrder(root.Right)) yield return v;
    }

    // Pré-ordre (racine, gauche, droite)
    public static IEnumerable<T> PreOrder<T>(Node<T> root)
    {
        if (root == null) yield break;

        yield return root.Value;
        foreach (var v in PreOrder(root.Left)) yield return v;
        foreach (var v in PreOrder(root.Right)) yield return v;
    }

    // Post-ordre (gauche, droite, racine)
    public static IEnumerable<T> PostOrder<T>(Node<T> root)
    {
        if (root == null) yield break;

        foreach (var v in PostOrder(root.Left)) yield return v;
        foreach (var v in PostOrder(root.Right)) yield return v;
        yield return root.Value;
    }
}

public class Demo1
{
    public static void Main()
    {
        // Construction d’un petit arbre binaire (pas un BST)
        var root = new Node<string>("B");
        root.Left = new Node<string>("A");
        root.Right = new Node<string>("D");
        root.Right.Left = new Node<string>("C");
        root.Right.Right = new Node<string>("E");

        Console.WriteLine("InOrder   : " + string.Join(", ", BinaryTree.InOrder(root)));
        Console.WriteLine("PreOrder  : " + string.Join(", ", BinaryTree.PreOrder(root)));
        Console.WriteLine("PostOrder : " + string.Join(", ", BinaryTree.PostOrder(root)));

        Console.WriteLine("\nAppuyez sur une touche pour quitter...");
        Console.ReadKey();
    }
}