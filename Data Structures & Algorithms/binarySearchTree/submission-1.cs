class TreeMap {

    private TreeNode root;
    public TreeMap() {
        root = null;
    }

    public void Insert(int key, int val) 
    {
       root = InsertHelper(root, key, val);
    }

    private TreeNode InsertHelper(TreeNode root, int key, int val)
    {
        if(root is null)
        {
            return new TreeNode(key, val);
        }

        if(key < root.Key)
        {
                root.Left = InsertHelper(root.Left, key, val);
        }
        else if(key > root.Key)
        {
                root.Right = InsertHelper(root.Right, key, val);
        }
        else
        {
            root.Value = val;
        }
        return root;
    }

    public int Get(int key) {
        TreeNode current = root;
        while(current != null)
        {
            if(key < current.Key)
            {
                current = current.Left;
            }
            else if(key > current.Key)
            {
                current = current.Right;
            }
            else
            {
                return current.Value;
            }
        }

        return -1;
    }

    public int GetMin() {
        TreeNode current = root;
        while(current != null && current.Left != null)
        {
            current = current.Left;
        }
        return current?.Value ?? -1;
    }

    public int GetMax() {
        TreeNode current = root;
        while(current != null && current.Right != null)
        {
            current = current.Right;
        }
        return current?.Value ?? -1;
    }

    public void Remove(int key) {
        root = RemoveHelper(root, key);
    }

    private TreeNode RemoveHelper(TreeNode root, int key)
    {
        if(root is null)
        {
            return null;
        }

        if(key < root.Key)
        {
            root.Left = RemoveHelper(root.Left, key);
        }
        else if(key > root.Key)
        {
            root.Right = RemoveHelper(root.Right, key);
        }
        else
        {
            if(root.Left == null)
            {
                return root.Right;
            }
            else if(root.Right == null)
            {
                return root.Left;
            }
            else
            {
                TreeNode min = FindMin(root.Right);
                root.Key = min.Key;
                root.Value = min.Value;
                root.Right = RemoveHelper(root.Right, min.Key);
            }
        }
        return root;
    }

    private TreeNode FindMin(TreeNode node)
    {
        while(node != null && node.Left != null)
        {
            node = node.Left;
        }
        return node;
    }

    public List<int> GetInorderKeys() {
        return GetInorderKeysHelper(root);
    }

    private List<int> GetInorderKeysHelper(TreeNode root)
    {
        List<int> result = new();
        if(root == null)
        {
            return result;
        }

        result.AddRange(GetInorderKeysHelper(root.Left));
        result.Add(root.Key);
        result.AddRange(GetInorderKeysHelper(root.Right));

        return result;
    }

}

public class TreeNode
{
    public int Key {get; set;}
    public int Value {get; set;}
    public TreeNode Left {get; set;}
    public TreeNode Right {get; set;}

    public TreeNode(int key, int value)
    {
        Key = key;
        Value = value;
    }

}
