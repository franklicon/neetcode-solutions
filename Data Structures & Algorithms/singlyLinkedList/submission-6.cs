public class  LinkedList
{
    private SinglyLinkedListNode _head;
    private SinglyLinkedListNode _tail;

    public LinkedList() 
    {
        _head = new SinglyLinkedListNode(-1);
        _tail = _head;
    }

    public int Get(int index) 
    {
        SinglyLinkedListNode current = _head.Next;
        int i = 0;
        
        while (current != null)
        {
            if (i == index)
            {
                return current.Value;
            }
            current = current.Next;
            i++;
        }

        return -1;
    }

    public void InsertHead(int val) 
    {
        SinglyLinkedListNode newNode = new(val);

        newNode.Next = _head.Next;
        _head.Next = newNode;

        if (_head == _tail)
        {
            _tail = newNode;
        }
    }

    public void InsertTail(int val) 
    {
        SinglyLinkedListNode newNode = new(val);

        _tail.Next = newNode;
        _tail = newNode;
    }

    public bool Remove(int index) 
    {
        SinglyLinkedListNode current = _head;
        int i = 0;

        while (current != null && i < index)
        {
            current = current.Next;
            i++;
        }

        if (current != null && current.Next != null)
        {
            if (current.Next == _tail)
            {
                _tail = current;
            }
            current.Next = current.Next.Next;
            return true;
        }

        return false;
    }

    public List<int> GetValues() 
    {
        List<int> values = new();
        SinglyLinkedListNode current = _head.Next;

        while(current != null)
        {
            values.Add(current.Value);
            current = current.Next;
        }

        return values;
    }
}

public class SinglyLinkedListNode
{
    public int Value {get; set;}
    public SinglyLinkedListNode? Next {get; set;}

    public SinglyLinkedListNode(int value)
    {
        Value = value;
    }
}