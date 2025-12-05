using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace data_projrct
{
    public static class functions
    {
        public static int BinarySearchByText(List<Word> list, string text)
        {
            int low = 0;
            int high = list.Count - 1;

            while (low <= high)
            {
                int mid = (low + high) / 2;
                int cmp = string.Compare(text, list[mid].Text, StringComparison.OrdinalIgnoreCase);

                if (cmp == 0)
                    return mid;

                if (cmp > 0)
                    low = mid + 1;
                else
                    high = mid - 1;
            }

            return -1;
        }

        
        

        
        public static void InsertWordSorted(List<Word> wordsList, Word newWord)
        {
            if (wordsList.Count == 0 ||
                string.Compare(newWord.Text, wordsList[wordsList.Count - 1].Text) > 0)
            {
                wordsList.Add(newWord);
                return;
            }

            int i = wordsList.Count - 1;
            wordsList.Add(null); 
            while (i >= 0 && string.Compare(wordsList[i].Text, newWord.Text) > 0)
            {
                wordsList[i + 1] = wordsList[i];
                i--;
            }

            wordsList[i + 1] = newWord;
        }

        
        public static int BinarySearchInsertPosition(List<Word> list, Word newWord)
        {
            int left = 0;
            int right = list.Count - 1;

            while (left <= right)
            {
                int mid = (left + right) / 2;
                int compare = string.Compare(newWord.Text, list[mid].Text, StringComparison.OrdinalIgnoreCase);

                //if (compare == 0)
                    //return mid;

                if (compare >= 0)
                    left = mid + 1;
                else
                    right = mid - 1;
            }

            return left;
        }

        


        public static void InsertBinaryWordSorted(List<Word> wordsList, Word newWord)
        {
            int pos = BinarySearchInsertPosition(wordsList, newWord);
            InsertWordSorted(wordsList, newWord);
        }
        public static class WordFunctions
        {
            public static void InsertWordSorted(List<Word> wordsList, Word newWord)
            {
                if (wordsList.Count == 0)
                {
                    wordsList.Add(newWord);
                    return;
                }

                int left = 0;
                int right = wordsList.Count - 1;
                int position = 0;

                while (left <= right)
                {
                    int mid = (left + right) / 2;
                    int compare = string.Compare(newWord.Text, wordsList[mid].Text, StringComparison.OrdinalIgnoreCase);

                    if (compare == 0)
                    {
                        position = mid;
                        break;
                    }
                    else if (compare > 0)
                    {
                        left = mid + 1;
                        position = left;
                    }
                    else
                    {
                        right = mid - 1;
                        position = mid;
                    }
                }

                while (position < wordsList.Count &&
                       string.Compare(wordsList[position].Text, newWord.Text, StringComparison.OrdinalIgnoreCase) == 0)
                {
                    position++;
                }

                wordsList.Insert(position, newWord);
            }
        }

    }
}
