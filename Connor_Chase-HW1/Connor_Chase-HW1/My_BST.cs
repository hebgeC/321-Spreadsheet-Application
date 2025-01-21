using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Connor_Chase_HW1
{
    internal class MyBST
    {
        public MyBST() { }
        public MyBST(int num) { pHead = new MyBSTNode(num); }
        /*
        what do i need? BASICS for assignment
        
        -node with 2 child pointers and value
        -insert
        -printInOrder
        */

        private MyBSTNode? pHead; // ? means it can be null

        public void insert(int num)
        {
            if (pHead == null) 
            {
                pHead = new MyBSTNode(num);
                return;
            }
            insert(num, pHead);
        }
        private void insert(int num, MyBSTNode node)
        {
            if (node.Val ==  num) { return; }
            if (num > node.Val) // num goes to the RIGHT
            {
                if (node.Right == null) // end of right tree
                {
                    node.Right = new MyBSTNode(num); 
                }
                else { insert(num, node.Right); }
            }
            else // num goes to the LEFT
            {
                if (node.Left == null) // end of left tree
                {
                    node.Left = new MyBSTNode(num);
                }
                else { insert(num, node.Left); }
            }
        }


        public int count()
        {
            return count(pHead);
        }
        private int count(MyBSTNode root)
        {
           if (root == null) { return 0; }
           return 1 + count(root.Left) + count(root.Right);
        }


        public int levels()
        {
            return levels(pHead);
        }
        private int levels(MyBSTNode root)
        {
           if (root == null) { return 0; }
           return Math.Max( 1 + levels(root.Left), 1 + levels(root.Right));
        }

        public bool empty()
        {
            return pHead == null;
        }
        public bool empty(MyBSTNode root)
        {
            return root == null;
        }


        public void printInOrder()
        {
            if (!empty()) { printInOrder(pHead); }
        }
        private void printInOrder(MyBSTNode node)
        {
            if (!empty(node.Left)) {  printInOrder(node.Left); } // if the left isnt null, continue down that path
            Console.WriteLine(node.Val);
            if (!empty(node.Right)) { printInOrder(node.Right); }
        }

    }


    internal class MyBSTNode
    {
        public MyBSTNode() { } // default
        public MyBSTNode(int val) { Val = val; }


        public MyBSTNode? Left { get; set; } // PROPERTY
        public MyBSTNode? Right { get; set; } // PROPERTY
        public int Val { get; set; } // PROPERTY
    };
};
