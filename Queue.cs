using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Yakir
{
    public class Queue<T>
    {
        private Node<T> first;

        private Node<T> lest;

        public Queue()
        {
            this.first = null;
            this.lest = null;
        }

        public bool IsEmpty()
        {
            return this.first == null && this.lest == null;
        }

        public T Head()
        {
            return this.first.GetValue();
        }

        public void Insert(T value)
        {
            if (this.IsEmpty())
            {
                this.first = new Node<T>(value);
                this.lest = this.first;
            }

            else
            {
                Node<T> temp = new Node<T>(value);
                this.lest.SetNext(temp);
                this.lest = this.lest.GetNext();
            }
        }

        public T Remove()
        {
            Node<T> temp = this.first;
            this.first = temp.GetNext();
            temp.SetNext(null);
            if (this.first == null)
            {
                this.lest = null;
            }

            return temp.GetValue();
        }

        public override string ToString()
        {
            string str = "[";
            Node<T> temp = this.first;
            if (temp != null)
            {
                while (temp.GetNext() != null)
                {
                    str += temp.GetValue().ToString() + ",";
                    temp = temp.GetNext();
                }
                str += temp.GetValue().ToString();
            }
            str += "]";
            return str;
        }
    }
}