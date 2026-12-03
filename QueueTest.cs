using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Yakir
{
    public class QueueTest
    {
        public static void Run()
        {
            Queue<int> q = new Queue<int>();

            q.Insert(4);
            q.Insert(6);
            q.Insert(3);
            q.Insert(5);
            q.Insert(8);
            q.Insert(7);

            Queue<string> qS = new Queue<string>();

            qS.Insert("black");
            qS.Insert("red");
            qS.Insert("gold");
            qS.Insert("green");
            qS.Insert("brown");
            qS.Insert("Black");

            //Console.WriteLine(IsInQueue(q, 5));
            //Console.WriteLine(IsInQueue(q, 3));
            //RemoveDuplicates(q);
            //Console.WriteLine(RemoveDuplicates);
            //Console.WriteLine(BallsToGold(qS , 2));
        }

        public static bool IsInQueue<T>(Queue<T> q, T value)
        {
            Queue<T> temp = new Queue<T>();
            int count = 0;
            bool found = false;

            while (!q.IsEmpty())
            {
                T x = q.Remove();

                if (Equals(x, value))
                {
                    count++;
                }

                else
                {
                    count = 0;
                }

                if (count > 1)
                {
                    found = true;
                }

                temp.Insert(x);
            }

            while (!temp.IsEmpty())
            {
                q.Insert(temp.Remove());
            }

            return found;
        }

        public static void RemoveDuplicates(Queue<int> q)
        {
            Queue<int> temp = new Queue<int>();

            while (!q.IsEmpty())
            {
                int x = q.Remove();

                if (IsInQueue(temp, x) == false)
                {
                    temp.Insert(x);
                }
            }

            while (!temp.IsEmpty())
            {
                q.Insert(temp.Remove());
            }
        }

        public static bool BallsToGold(Queue<string> qS, int x)
        {
            int count = 0;

            while (qS.Head() != "gold")
            {
                string s = qS.Remove();
                count++;
                qS.Insert(s);
            }

            if (count == x)
            {
                return true;
            }

            else
            {
                return false;
            }
        }

        public static Stack<int> SortedQueue(Queue<int> q)
        {
            Stack<int> stk = new Stack<int>();

            while (!q.IsEmpty())
            {
                int min = q.Remove();
                q.Insert(-1);

                while (q.Head() != -1)
                {
                    int num = q.Remove();

                    if (num < min)
                    {
                        q.Insert(min);
                        min = num;
                    }

                    else
                    {
                        q.Insert(num);
                    }
                }

                q.Remove();
                stk.Push(min);
            }

            return stk;
        }

        public static void MergeQueues(Queue<int> q1, Queue<int> q2)
        {
            Queue<int> temp = new Queue<int>();

            while (!q1.IsEmpty() && !q2.IsEmpty())
            {
                if (q1.Head() <= q2.Head())
                {
                    temp.Insert(q1.Remove());
                }
                else
                {
                    temp.Insert(q2.Remove());
                }
            }

            while (!q1.IsEmpty())
            {
                temp.Insert(q1.Remove());
            }

            while (!q2.IsEmpty())
            {
                temp.Insert(q2.Remove());
            }

            while (!temp.IsEmpty())
            {
                q1.Insert(temp.Remove());
            }
        }
    }
}
