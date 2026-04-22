class Deque {

    public Node? Head;
    public Node? Tail;
    private int Count = 0;
    public Deque() {
    }

    public bool isEmpty() {
        return Count == 0;
    }

    public void append(int value) {
        Node newNode = new(value);
        if(Tail == null)
        {
            Head = newNode;
            Tail = newNode;
        }
        else
        {
            Tail.Next = newNode;
            newNode.Prev = Tail;
            Tail = newNode;
        }
        Count++;
    }

    public void appendleft(int value) {
        Node newNode = new(value);
        if(Head == null)
        {
            Head = newNode;
            Tail = newNode;
        }
        else
        {
            newNode.Next = Head;
            Head.Prev = newNode;          
            Head = newNode;
        }
        Count++;
    }

    public int pop() {
        if(isEmpty())
        {
            return -1;
        }

        int value = Tail.Value;

        if(Head == Tail)
        {
            Head = null;
            Tail = null;
            Count--;
            return value;
        }

        Node node = Tail.Prev;
        node.Next = null;
        Tail = node;

        Count--;
        return value;
    }

    public int popleft() {
        if(isEmpty())
        {
            return -1;
        }

        int value = Head.Value;

        if(Head == Tail)
        {
            Head = null;
            Tail = null;
            Count--;
            return value;
        }

        Node node = Head.Next;
        node.Prev = null;
        Head = node;

        Count--;
        return value;
    }
}

public class Node 
{
    public int Value {get; set;}
    public Node? Next {get; set;}
    public Node? Prev {get; set;}

    public Node(int val)
    {
        Value = val;
    }
}