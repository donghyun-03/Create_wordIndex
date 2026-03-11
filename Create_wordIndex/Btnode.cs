using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Create_wordIndex
{
    public class LineNode
    {
        public int LineNumber;
        public LineNode Next;

        public LineNode(int lineNumber)
        {
            LineNumber = lineNumber;
            Next = null;
        }
    }
    public class WordNode
    {
        public string Word;
        public LineNode Lines;

        public WordNode(string word)
        {
            Word = word;
            Lines = null;
        }

        // Lines 연결 리스트에 새 라인 번호 추가
        public void AddLine(int lineNumber)
        {
            // 이미 존재하는 line 번호는 추가하지 않음
            LineNode current = Lines;
            LineNode prev = null;
            while (current != null)
            {
                if (current.LineNumber == lineNumber) return;
                prev = current;
                current = current.Next;
            }

            if (prev == null)
                Lines = new LineNode(lineNumber);
            else
                prev.Next = new LineNode(lineNumber);
        }
    }
    public class Btnode
    {
        public Btnode LeftChild;
        public WordNode WordNode;
        public Btnode RightChild;

        public Btnode(string word, int linenumber)
        {
            WordNode = new WordNode(word);
            LeftChild = null;
            RightChild = null;
            WordNode.AddLine(linenumber);
        }

        public Btnode AddNode(string word, int linenumber)
        {
            int cmp = string.Compare(word, WordNode.Word, StringComparison.Ordinal);
            if (cmp < 0)
            {
                if (LeftChild == null) LeftChild = new Btnode(word, linenumber);
                else LeftChild = LeftChild.AddNode(word, linenumber);
            }
            else if (cmp > 0)
            {
                if (RightChild == null) RightChild = new Btnode(word, linenumber);
                else RightChild = RightChild.AddNode(word, linenumber);
            }
            else
            {
                WordNode.AddLine(linenumber);
            }

            return this;
            //return Balance();
        }

        private int Height(Btnode node)
        {
            if (node == null) return 0;
            return 1 + Math.Max(Height(node.LeftChild), Height(node.RightChild));
        }

        private int BalanceFactor()
        {
            return Height(LeftChild) - Height(RightChild);
        }

        private Btnode RotateRight()
        {
            Btnode newRoot = LeftChild;
            LeftChild = newRoot.RightChild;
            newRoot.RightChild = this;
            return newRoot;
        }

        private Btnode RotateLeft()
        {
            Btnode newRoot = RightChild;
            RightChild = newRoot.LeftChild;
            newRoot.LeftChild = this;
            return newRoot;
        }

        private Btnode Balance()
        {
            int balance = BalanceFactor();

            // Left heavy
            if (balance > 1)
            {
                if (LeftChild != null && LeftChild.BalanceFactor() < 0)
                    LeftChild = LeftChild.RotateLeft();
                return RotateRight();
            }
            // Right heavy
            if (balance < -1)
            {
                if (RightChild != null && RightChild.BalanceFactor() > 0)
                    RightChild = RightChild.RotateRight();
                return RotateLeft();
            }

            return this;
        }

        public WordNode FindWord(Btnode node, string word)
        {
            if (node == null) return null;
            int cmp = string.Compare(word, node.WordNode.Word, StringComparison.Ordinal);

            if (cmp < 0)
            {
                if (node.LeftChild == null) return null;
                else return FindWord(node.LeftChild, word);
            }
            else if (cmp > 0)
            {
                if (node.RightChild == null) return null;
                else return FindWord(node.RightChild, word);
            }
            else
            {
                return node.WordNode;
            }
        }
    }
}
