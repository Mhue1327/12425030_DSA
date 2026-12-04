using System;
using System.Collections.Generic;
using System.Text;

namespace Buoi04_Cay
{
    public class Node
    {
        public int info;
        public Node left;
        public Node right;

        public Node(int value)
        {
            info = value;
            left = null;
            right = null;
        }
    }
}
