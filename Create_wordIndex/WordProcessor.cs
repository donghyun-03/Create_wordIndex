using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Drawing;

namespace Create_wordIndex
{
    class WordProcessor
    {
        public Btnode root;
        public static HashSet<string> stopwords;
        public WordProcessor()
        {
            root = null;
            stopwords = new HashSet<string>();

            using (StreamReader readder = new StreamReader("./stopwords.txt"))
            {
                while (!readder.EndOfStream) stopwords.Add(readder.ReadLine());
            }
        }

        public Btnode OpenFile(string path, RichTextBox outputcontrol)
        {
            string line;
            int n = 0;

            if(File.Exists(path))
            {
                using(StreamReader readder = new StreamReader(path))
                {
                    while (!readder.EndOfStream)
                    {
                        n += 1;
                        line = readder.ReadLine();
                        string[] words = line.Split(' ');
                        WriteWords(words, outputcontrol);
                        words = RemoveStopWords(words);
                        foreach (string word in words)
                        {
                            if (!string.IsNullOrEmpty(word))
                            {
                                if (root == null) root = new Btnode(word,n);
                                else root = root.AddNode(word, n);
                            }
                        }
                    }
                }
            }
            return root;
        }
        public string[] RemoveStopWords(string[] words)
        {
            for (int i = 0;i<words.Length;i++)
            {
                string trimed = words[i].Trim().ToLower();
                trimed = new string(trimed.Where(char.IsLetterOrDigit).ToArray());
                if (stopwords.Contains(trimed) || string.IsNullOrEmpty(trimed)) words[i] = "";
                else words[i] = trimed;
            }
            return words;
        }
        public void WriteWords(string[] words, RichTextBox outputcontrol)
        {
            foreach (string word in words)
            {
                outputcontrol.AppendText(word + " ");
            }
            outputcontrol.AppendText(Environment.NewLine);
        }
        public void PrintWordIndex(Btnode node ,TextBox outputcontrol)
        {
            if (node == null) return;

            if (node.WordNode != null) 
            {
                PrintWordIndex(node.LeftChild, outputcontrol);

                outputcontrol.AppendText($"{node.WordNode.Word,-20}:");
                LineNode current = node.WordNode.Lines;
                while (current != null)
                {
                    outputcontrol.AppendText(current.LineNumber.ToString()+" ");
                    current = current.Next;
                }
                outputcontrol.AppendText(Environment.NewLine);

                PrintWordIndex(node.RightChild, outputcontrol);
            }
        }
        public void SearchWords(RichTextBox outputcontrol, string searchword, int line = 0)
        {
            searchword = searchword.Trim().ToLower();
            string text = null;
            int lineStartIndexInRtb = 0; // RichTextBox 전체 텍스트에서 라인의 시작 인덱스

            if (line == 0) text = outputcontrol.Text;
            else
            {
                WordNode word = root.FindWord(root, searchword);
                if (word == null) return;

                LineNode temp = word.Lines;
                bool linefound = false;
                while (temp != null)
                {
                    if (line == temp.LineNumber)
                    {
                        linefound = true;
                        break;
                    }
                    temp = temp.Next;
                }
                if (!linefound) return;

                int lineindex = line - 1;

                if (lineindex >= 0 && lineindex < outputcontrol.Lines.Length)
                {
                    text = outputcontrol.Lines[lineindex];
                    lineStartIndexInRtb = outputcontrol.GetFirstCharIndexFromLine(lineindex);
                }
                else
                {
                    return;
                }
            }

            if (string.IsNullOrEmpty(text)) return;

            List<int> indexes = FindAllIndexes(text, searchword);

            outputcontrol.SelectAll();
            outputcontrol.SelectionBackColor = Color.White;

            foreach (int index in indexes)
            {
                int absoluteIndex = lineStartIndexInRtb + index;

                outputcontrol.Select(absoluteIndex, searchword.Length);
                outputcontrol.SelectionBackColor = Color.Yellow;
            }
        }
        public List<int> FindAllIndexes(string text, string word)
        {
            List<int> indexes = new List<int>(5000);
            int index = 0;

            while ((index = text.IndexOf(word, index, StringComparison.OrdinalIgnoreCase)) != -1)
            {
                if (indexes.Count < 5000)
                {
                    indexes.Add(index);
                    index += word.Length; // 다음 검색 위치로 이동
                }
                else
                {   
                    break;
                }
            }
            return indexes;
        }
    }
}