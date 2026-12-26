
namespace LAN_Department_Hub.DSA
{
    public class QueueDSA<T>
    {
        private class Node
        {
            public T Data;
            public Node? Next;

            public Node(T data)
            {
                Data = data;
                Next = null;
            }
        }

        private Node? front;
        private Node? rear;

        public int Count { get; private set; }

        public bool IsEmpty()
        {
            return front == null;
        }

        // Insert element at the rear
        public void Enqueue(T item)
        {
            Node newNode = new Node(item);

            if (rear == null)
            {
                front = newNode;
                rear = newNode;
            }
            else
            {
                rear.Next = newNode;
                rear = newNode;
            }

            Count++;
        }

        // Remove element from the front
        public T? Dequeue()
        {
            if (front == null)
                return default;

            T item = front.Data;

            front = front.Next;

            if (front == null)
                rear = null;

            Count--;

            return item;
        }

        // View the first element without removing it
        public T? Peek()
        {
            if (front == null)
                return default;

            return front.Data;
        }
    }
}
