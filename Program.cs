using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GenaricsAssignment2
{
    internal class Program
    {
        #region 3
        public static void reverseQueue(Queue<int> qu)
        {
            Stack<int> st=new Stack<int>();
            int[] myarr=qu.ToArray();
            for (int i = 0; i < myarr.Length; i++)
            {
                st.Push(myarr[i]);
            }
            foreach (var item in st)
            {
                Console.WriteLine(item);
            }
        }
        #endregion

        #region 4
        public static bool isBalanced(string statement)
        {
            Stack<char> stack = new Stack<char>();
            foreach (char character in statement)
            {
                if (character == '(' || character == '[' || character == '{')
                    stack.Push(character);
                else if (character == ')' || character == ']' || character == '}')
                {
                    char top = stack.Pop();

                    if ((character == ')' && top != '(') || (character == '}' && top != '{') || (character == ']' && top != '['))
                    {
                        return false;
                    }
                }
            }
            return stack.Count == 0;
        }
        #endregion

        #region 5
        public static void removeDuplicate(ArrayList ar)
        {
            string val;
            for (int i = 0; i<ar.Count; i++) {
                 val = (string)ar[i];
                for (int j = i+1; j < ar.Count; j++)
                {
                    if((string)ar[j] == val)
                    {
                        ar.RemoveAt(j);
                    }
                }
            }
            foreach (string item in ar)
            {
                Console.WriteLine(item);
            }
        }
        #endregion

        #region 6
        public static void RemoveOddNumbers(ArrayList myArray)
        {
            for (int i = 0; i < myArray.Count; i++) {
                
                    if((int)myArray[i]%2!=0)
                    myArray.RemoveAt(i);
        }
            foreach (int item in myArray)
            {
                Console.WriteLine(item);
            }
        }
        #endregion

        #region 8
        public static void searchTarget(Stack<int> st, int number)
        { 
            int[] newArray = st.ToArray();
            if (st.Contains(number))
            {
                int count = Array.IndexOf(newArray,number);
                Console.WriteLine($"Target was found successfully and the count = {count}");
            }
        }
        #endregion

        #region 10
        public static void calcsum(ArrayList arr, int sum)
        {
            for (int i = 0; i < arr.Count; i++) { 
            if ((int)arr[i] + (int)arr[i+1] == sum)
                Console.WriteLine($"[{arr[i]},{arr[i+1]}]");
            else if ((int)arr[i] + (int)arr[i+1] + (int)arr[i+2] == sum)
                Console.WriteLine($"[{arr[i]},{arr[i+1]},{arr[i+2]}]");
            else if ((int)arr[i] + (int)arr[i+1] + (int)arr[i+2] + (int)arr[i+3] == sum)
                Console.WriteLine($"[{arr[i]},{arr[i+1]},{arr[i + 2]},{arr[i + 3]}]");
            else if ((int)arr[i] + (int)arr[i + 1] + (int)arr[i + 2] + (int)arr[i + 3] + (int)arr[i + 4] == sum)
                Console.WriteLine($"[{arr[i]},{arr[i+1]},{arr[i+2]},{arr[i + 3]},{arr[4]}]");
            else
                Console.WriteLine("No sum found");
            }
        }
        #endregion

        #region 11.
        public static void queueReverse(Queue<int> qu, int num)
        {
            List<int> list = new List<int>();
            for (int i = 0; i < num; i++)
            {
                list.Add(qu.Dequeue());
            }
            list.Reverse();
            foreach (int item in list)
            {
                qu.Enqueue(item);
            }
            int remaining = qu.Count - num;
            for (int i = 0; i < remaining; i++)
            {
                qu.Enqueue(qu.Dequeue());
            }

        }
            #endregion
            static void Main(string[] args)
            {
            #region 1. Given an array  consists of  numbers with size N and number of queries, in each query you will be given an integer X, and you should print how many numbers in array that is greater than  X.
            //Console.Write("Enter the size of the array: ");
            //int.TryParse(Console.ReadLine(), out int size);
            //Console.Write("Enter the number of queries: ");
            //int.TryParse(Console.ReadLine(), out int queries);
            //int[] array = new int[size];
            //int[] Query = new int[queries];
            //for (int i = 0;i < size; i++)
            //{
            //    Console.WriteLine($"Enter the element {i+1}");
            //    int.TryParse(Console.ReadLine(), out int ele);
            //    array[i] = ele;
            //}
            //for (int i = 0; i < queries; i++)
            //{
            //    Console.WriteLine($"Enter Query {i + 1}");
            //    int.TryParse(Console.ReadLine(), out int que);
            //    Query[i] = que;
            //}
            //foreach (int qu in Query)
            //{
            //    int count = 0;
            //    foreach (int number in array)
            //    {
            //        if (number > qu)
            //            count++;
            //    }
            //    Console.WriteLine(count);
            //}
            #endregion

            #region 2. Given a number N and an array of N numbers. Determine if it's palindrome or not.
            //Console.WriteLine("enter the number of elements: ");
            //int.TryParse(Console.ReadLine(), out int n);
            //int[] arr = new int[n];
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    Console.WriteLine($"enter the elements {i+1}: ");
            //    int.TryParse(Console.ReadLine(), out int item); 
            //    arr[i] = item;
            //}
            //int[] reversedarr = (int[])arr.Clone();
            //Array.Reverse(reversedarr);
            //if (reversedarr.SequenceEqual(arr))
            //    Console.WriteLine("Yes");
            //else
            //    Console.WriteLine("No");
            #endregion

            #region 3. Given a Queue, implement a function to reverse the elements of a queue using a stack.
            //Queue<int> Q1 = new Queue<int>();
            //for (int i = 0; i < 4; i++) {
            //    Console.WriteLine("Enter the number: ");
            //    int.TryParse(Console.ReadLine(), out int val);
            //    Q1.Enqueue(val);
            //}
            //Console.WriteLine("After reverse---------");
            //reverseQueue(Q1);
            #endregion

            #region 4. Given a Stack, implement a function to check if a string of parentheses is balanced using a stack. 
            //string text = "{Hiii";
            //Console.WriteLine(text);
            //if (isBalanced(text))
            //    Console.WriteLine("Balanced");
            //else
            //    Console.WriteLine("Not Balanced");
            #endregion

            #region 5. Given an array, implement a function to remove duplicate elements from an array.
            //ArrayList array=new ArrayList() { "Ali","Sara","Mohamed","Sara"};
            //foreach (string item in array)
            //{
            //    Console.WriteLine(item);
            //}
            //Console.WriteLine("---------- After removing the duplicate ----------------");
            //removeDuplicate(array);
            #endregion

            #region 6. Given an array list , implement a function to remove all odd numbers from it.
            //ArrayList arr = new ArrayList() { 1,2,3,4,5,6,7,8,9,10};
            //foreach (int item in arr)
            //{
            //    Console.WriteLine(item);
            //}
            //Console.WriteLine("After removing the odd numbers:");
            //RemoveOddNumbers(arr);
            #endregion

            #region 7. Implement a queue that can hold different data types. 
            //Queue<object> queue = new Queue<object>();
            //queue.Enqueue(1);
            //queue.Enqueue("Apple");
            //queue.Enqueue(5.28);
            //foreach (var item in queue)
            //{
            //    Console.WriteLine(item); 
            //}
            #endregion

            #region 8. Create a function that pushes a series of integers onto a stack. Then, search for a target integer in the stack.If the target is found, print a message indicating that the target was found how many elements were checked before finding the target(“Target was found successfully and the count = 5”).If the target is not found, print a message indicating that the target was not found(“Target was not found”).
            //Stack<int> stack = new Stack<int>();
            //Console.WriteLine("Enter the number of elements: ");
            //int.TryParse(Console.ReadLine(), out int cap);
            //for (int i = 0; i < cap; i++)
            //{
            //    Console.WriteLine($"Enter element {i+1}: ");
            //    int.TryParse(Console.ReadLine(), out int val);
            //    stack.Push(val);
            //}
            //Console.WriteLine("Enter the number you search for: ");
            //int.TryParse(Console.ReadLine(), out int number);
            //searchTarget(stack,number);
            #endregion

            #region 9. Given two arrays, find their intersection. Each element in the result should appear as many times as it shows in both arrays. 
            //Console.WriteLine("Enter the number of element of the first array: ");
            //int.TryParse(Console.ReadLine(), out int n1);
            //int[] firstArray = new int[n1];
            //for (int i = 0; i < n1; i++)
            //{
            //    Console.WriteLine($"Enter element number {i + 1} in the first array: ");
            //    int.TryParse(Console.ReadLine(), out int val1);
            //    firstArray[i] = val1;
            //}
            //Console.WriteLine("---------------------------------");
            //Console.WriteLine("Enter the number of element of the second array: ");
            //int.TryParse(Console.ReadLine(), out int n2);
            //int[] secondArray = new int[n2];
            //for (int i = 0; i < n2; i++)
            //{
            //    Console.WriteLine($"Enter element number {i + 1} in the second array: ");
            //    int.TryParse(Console.ReadLine(), out int val1);
            //    secondArray[i] = val1;
            //}
            //Console.WriteLine("---------------------------------");
            //Console.Write($"[{string.Join(",", firstArray)}], ");
            //Console.Write($"[{string.Join(",", secondArray)}]");
            //Console.WriteLine();
            //var common = firstArray.Intersect(secondArray);
            //string appear = string.Join(", ", common);
            //Console.WriteLine($"[{appear}]");
            #endregion

            #region 10. Given an ArrayList of integers and a target sum, find if there is a contiguous sub list that sums up to the target.
            //ArrayList myArray = new ArrayList();
            //Console.WriteLine("enter the 5 elements: ");
            //for (int i = 0; i < 5; i++) {
            //    int.TryParse(Console.ReadLine(), out int item);
            //    myArray.Add(item);
            //}
            //Console.WriteLine("Enter the target sum: ");
            //int.TryParse(Console.ReadLine(), out int sum);
            //calcsum(myArray, sum);
            #endregion

            #region 11. Given a queue reverse first K elements of a queue, keeping the remaining elements in the same order
            //Queue<int> myQueue = new Queue<int>();
            //Console.WriteLine("Enter 5 numbers");
            //int.TryParse(Console.ReadLine(), out int q1);
            //int.TryParse(Console.ReadLine(), out int q2);
            //int.TryParse(Console.ReadLine(), out int q3);
            //int.TryParse(Console.ReadLine(), out int q4);
            //int.TryParse(Console.ReadLine(), out int q5);
            //myQueue.Enqueue(q1);
            //myQueue.Enqueue(q2);
            //myQueue.Enqueue(q3);
            //myQueue.Enqueue(q4);
            //myQueue.Enqueue(q5);
            //Console.WriteLine("How many number do you want to reverse? ");
            //int.TryParse(Console.ReadLine(), out int num);
            //queueReverse(myQueue,num);
            //Console.WriteLine("Queue after reversing elements: " + string.Join(" ", myQueue));
            //foreach (int element in myQueue)
            //    {
            //        Console.WriteLine(element);
            //    }
            #endregion
        }
    }
    }

