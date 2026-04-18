using System;
using System.Runtime.ExceptionServices;
using System.Text;
namespace csharp
{
    class Program
    {
        static void Main(string[] args)
        {
            //loops
            //task1
            int n = 5;

            for (int i = 1; i <= n; i++)
            {
                if (i % 2 != 0)
                {

                    for (int j = 1; j <= i; j++)
                    {
                        Console.Write(j);
                    }
                }
                else
                {
                    for (int j = i; j >= 1; j--)
                    {
                        Console.Write(j);
                    }
                }
                Console.WriteLine();
            }
            //task2
            int n2 = 4;
            for(int i=1; i<=n2; i++)
            {
                for (int j=1; j<=i;j++)
                    {
                    Console.Write(j);
                }
                int spaces = 2 * (n2 - i);
                for (int j=1; j<=spaces; j++)
                {
                    Console.Write(" ");
                }

                for (int j=i; j>=1; j--)
                {
                    Console.Write(j);
                }
                Console.WriteLine();
            }
            //task3
            int n3 = 4;

            for (int i = 1; i <= n3; i++)
            {
                for (int j = 1; j <= n3 - i; j++)
                {
                    Console.Write(" ");
                }
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(j);
                }
                for (int j = i - 1; j >= 1; j--)
                {
                    Console.Write(j);
                }

                Console.WriteLine();

            }


            //task4
            int n4 = 4;
            for (int i = 1; i <= n4; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(2 * j - 1);
                }
                Console.WriteLine();
            }

            //task5
            int n5 = 4;

            for (int i = 1; i <= n5 ; i++)
            {
                int numToPrint = (int)Math.Pow(2, i - 1);

                for (int j = 1; j <= i; j++)
                {
                    Console.Write(numToPrint + " ");
                }
                Console.WriteLine();
            }

            //array
            //task3
            int[] ints = { 1, 1, 2, 2, 3, 1 };

            if (ints.Length == 0) return;

            Console.Write("[" + ints[0]);

            for (int i = 1; i < ints.Length; i++)
            {
                if (ints[i] == ints[i - 1])
                {
                    Console.Write("," + ints[i]);
                }
                else
                {
                    Console.Write("] [" + ints[i]);
                }
            }

                Console.WriteLine("]");
            
                        
            //task5
            int[] arr = { 1, 2, 2, 3,1,2 };
            int maxlength = 0;
            int currLength = 1;

            for (int i=1; i<arr.Length; i++)
            {
                    if (Math.Abs(arr[i] - arr[i-1])<=1 )
                    {
                       currLength++;
                    }

                    else
                    {
                        maxlength = Math.Max(maxlength, currLength);
                        currLength = 1;
                    }
                }
            maxlength = Math.Max(maxlength, currLength);
            Console.WriteLine(maxlength);

            //task7
            int [] arr7 = {5,7,10};
            int[] newarr= new int[arr7.Length];

            newarr[0] = arr7[0];

            for(int i = 1 ; i < arr7.Length; i++)
            {
                newarr[i] = arr7[i ]- arr7[i-1];
            }

            Console.WriteLine("[" + string.Join(", ", newarr) + "]");


            //task8
            int[] arr8 = { 1, -2, 3, -4, -5,5 };
            List<int> pos=new List<int>();
            List<int> neg=new List<int>();

            foreach (int num in arr8)
            {
                if (num >= 0)

                    pos.Add(num);
                else
                    neg.Add(num);
            }

            int[] res = new int[arr8.Length];
            int po = 0, ne = 0, l = 0;

            while (po < pos.Count && ne < neg.Count)
            {
                res[l++] = pos[po++];
                res[l++] = neg[ne++];
            }
            while (po <pos.Count) res[l++] = pos[po++];
            while (ne < neg.Count) res[l++] = neg[ne++];

            Console.WriteLine("[" + string.Join(", ", res) + "]");

            //task9
            int[] arr9 = { 1, 2, 3, 3 };
            int sum = arr9.Sum();
            int leftSum = 0;
            int index = -1;

            for (int i = 0; i < arr9.Length; i++)
            {
                int rightSum = sum - leftSum - arr9[i];
                if (leftSum == rightSum)
                {
                    index = i;
                    break;
                }
                leftSum += arr9[i];
            }
            Console.WriteLine(index);

            //string
            //task1
            string s = "aAbBbcC";
            Stack<char> stack = new Stack<char>();
            foreach (char c in s)
            {
                if (stack.Count > 0 && Math.Abs(stack.Peek() - c) == 32)
                {
                    stack.Pop();
                }
                else
                {
                    stack.Push(c);
                }
            }
            char[] result = stack.ToArray();
            Array.Reverse(result);
            string finalString = new string(result);

            Console.WriteLine($"\"{finalString}\"");


            //task2
            string s2 = "banana";
            Dictionary<char, int> charCount = new Dictionary<char, int>();
            
            foreach (char c in s2)
            {
                if (charCount.ContainsKey(c))
                {
                    charCount[c]++;
                }
                else
                {
                    charCount[c] = 1;
                }
            }
            string result2 = "";
            foreach (var pair in charCount)
            {
                result2 += pair.Key.ToString()+ pair.Value;

            }
            Console.WriteLine(result2);

            //task3
            string s3 = "aaBBcc";
            char[] result3 = s3.ToCharArray();

            for (int i = 0; i < result3.Length; i++)
            {
                if (i%2 ==0)
                {
                    result3[i] = char.ToLower(result3[i]);
                }
                else 
                {
                    result3[i] = char.ToUpper(result3[i]);
                }
            }
            Console.WriteLine(new string(result3));

            //task6
            string s6 = "aaabbccccde";
            int maxBlockLength = 0;
            int currentBlockLength = 1;

            for (int i = 1; i < s6.Length; i++)
            {
                if (s6[i] == s6[i - 1])
                {
                    currentBlockLength++;
                }
                else
                {
                    maxBlockLength = Math.Max(maxBlockLength, currentBlockLength);
                    currentBlockLength = 1;
                }
            }
            maxBlockLength = Math.Max(maxBlockLength, currentBlockLength);
            Console.WriteLine(maxBlockLength);

            //task7
            string s7 = "abcde";
            StringBuilder result7 = new StringBuilder();

            foreach (char c in s7)
            {
                result7.Append((char)(c + 1));
            }

            Console.WriteLine(result7.ToString());
            //end

        }
    }
}