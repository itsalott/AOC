using System.Collections.Generic;

namespace AdventOfCode
{
    public class PriorityQueue<T>
    {
        public int Count {
            get { return items.Count; }
        }
        
        //for now sorts with lowest prio first
        private List<(T item, int prio)> items;
        
        public PriorityQueue(int capacity)
        {
            items = new List<(T item, int prio)>(capacity);
        }
        
        public PriorityQueue()
        {
            items = new List<(T item, int prio)>();
        }

        public void Enqueue(T item, int prio)
        {
            if (items.Count == 0) {
                items.Add((item, prio));
                return;
            }

            (T item, int prio) buffer = (item, prio);
            bool swapRest = false;
            for (int i = 0; i < items.Count; i++) {
                if (swapRest || items[i].prio > prio) {
                    //swap items i and buffer, take items buffer to i + 1 into ne
                    (items[i], buffer) = (buffer, items[i]);
                    swapRest = true;
                }
            }
            items.Add(buffer);
        }
        
        public (T item, int prio) Dequeue()
        {
            (T item, int prio) result = items[0];
            items.RemoveAt(0);
            
            return result;
        }
    }
}