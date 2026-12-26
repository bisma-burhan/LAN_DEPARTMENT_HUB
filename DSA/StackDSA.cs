
namespace LAN_Department_Hub.DSA
{
    public class StackDSA<T>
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

        private Node? top;

        public int Count { get; private set; }

        public bool IsEmpty()
        {
            return top == null;
        }

        // Add an item to the top
        public void Push(T item)
        {
            Node newNode = new Node(item);

            newNode.Next = top;
            top = newNode;

            Count++;
        }

        // Remove the top item
        public T? Pop()
        {
            if (top == null)
                return default;

            T item = top.Data;

            top = top.Next;

            Count--;

            return item;
        }

        // View the top item without removing it
        public T? Peek()
        {
            if (top == null)
                return default;

            return top.Data;
        }
    }
}
