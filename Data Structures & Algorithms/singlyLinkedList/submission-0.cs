public class LinkedList {

    private ListNode? Head;
    private ListNode? Tail;

    public LinkedList() {
    }

    public int Get(int index) {
        if(index < 0)
        {
            return -1;
        }
        ListNode current = Head;
        int i = 0;
        while(current != null)
        {
            if(i == index)
            {
                return current.Value;
            }
            current = current.Next;
            i++;
        }
        return -1;
    }

    public void InsertHead(int val) {
        ListNode newNode = new(val, Head);
        Head = newNode;

        if(Tail is null)
        {
            Tail = newNode;
        }
    }

    public void InsertTail(int val) {
        ListNode newNode = new(val);
        if(Tail is null)
        {
            Head = newNode;
        }
        else
        {
            Tail.Next = newNode;
        }    
        Tail = newNode;   
    }

    public bool Remove(int index) {

        if(index < 0 || Head is null)
        {
            return false;
        }

        if(index == 0)
        {
            Head = Head.Next;
            if(Head == null)
            {
                Tail = null;
            }
            return true;
        }

        int i = 0;
        ListNode current = Head;
        while(i < index -1  && current != null)
        {
            current = current.Next;
            i++;
        }
        
        if(current != null && current.Next != null)
        {
            if(current.Next == Tail)
            {
                Tail = current;
            }
            current.Next = current.Next.Next;
            return true;
        }

        return false;
    }

    public List<int> GetValues() {
        List<int> values = new();
        ListNode current = Head;
        while(current != null)
        {
            values.Add(current.Value);
            current = current.Next;
        }

        return values;
    }
}

public class ListNode 
{
    public int Value {get; set;}
    public ListNode? Next {get; set;}

    public ListNode(int value)
    {
        Value = value;
    }

    public ListNode(int value, ListNode next)
    {
        Value = value;
        Next = next;
    }
    
    public ListNode()
    {

    }
}