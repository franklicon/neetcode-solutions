public class MinHeap {
    private List<int> _heap;

    public MinHeap() {
        _heap = new List<int> {0};
    }

    public void Push(int val) {
        _heap.Add(val);
        int i = _heap.Count - 1;
        while(i > 1 && _heap[i] < _heap[i/2])
        {
            (_heap[i], _heap[i/2]) = (_heap[i/2], _heap[i]);
            i = i / 2;
        }
    }

    public int? Pop() {
        if(_heap.Count <= 1)
        {
            return -1;
        }
        int min = 0;

        min = _heap[1];
        _heap[1] = _heap[_heap.Count - 1];
        _heap.RemoveAt(_heap.Count - 1);
        int i = 1;
        while(2 * i < _heap.Count)
        {
            if(2 * i + 1 < _heap.Count &&
                _heap[2 * i + 1] < _heap[2 * i] && _heap[2 * i + 1] < _heap[i])
            {
                (_heap[i], _heap[2 * i + 1]) = (_heap[2 * i + 1], _heap[i]);
                i = 2 * i + 1;
            }
            else if(_heap[2 * i] < _heap[i])
            {
                (_heap[i], _heap[2 * i]) = (_heap[2 * i], _heap[i]);
                i = 2 * i;
            }
            else
            {
                break;
            }
        }

        return min;
    }

    public int? Top() {
        if(_heap.Count <= 1)
        {
            return -1;
        }
        return _heap[1];
    }

    public void Heapify(List<int> nums) {
        _heap = new List<int> {0};
        _heap.AddRange(nums);
        int curr = _heap.Count / 2;
        while(curr > 0)
        {
            int i = curr;
            while(2 * i < _heap.Count)
            {
                if(2 * i + 1 < _heap.Count &&
                _heap[2 * i + 1] < _heap[2 * i] && _heap[2 * i + 1] < _heap[i])
                {
                    (_heap[i], _heap[2 * i + 1]) = (_heap[2 * i + 1], _heap[i]);
                    i = 2 * i + 1;
                }
                else if(_heap[2 * i] < _heap[i])
                {
                    (_heap[i], _heap[2 * i]) = (_heap[2 * i], _heap[i]);
                    i = 2 * i;
                }
                else
                {
                    break;
                }
            }
            curr--;
        }
    }

}