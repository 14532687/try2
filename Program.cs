using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class Program
{
    class HeapNode
    {
        public int Value { get; set; }      
        public int ListIndex { get; set; }       
        public int ElementIndex { get; set; }   

        public HeapNode(int value, int listIndex, int elementIndex)
        {
            Value = value;
            ListIndex = listIndex;
            ElementIndex = elementIndex;
        }
    }
    class MinHeapComparer : IComparer<HeapNode>
    {
        public int Compare(HeapNode x, HeapNode y)
        {
            return x.Value.CompareTo(y.Value);
        }
    }

    static void Main(string[] args)
    {
        try
        {
            string[] allLines = File.ReadAllLines("input.txt");
            int listCount = int.Parse(allLines[0]);
            List<int[]> sortedLists = new List<int[]>();
            for (int i = 1; i <= listCount; i++)
            {
                int[] numbers = allLines[i]
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                    .Select(int.Parse)
                    .ToArray();

                sortedLists.Add(numbers);
            }

            List<int> mergedResult = MergeSortedLists(sortedLists);
            File.WriteAllText("output.txt", string.Join(" ", mergedResult));
            Console.WriteLine("Сортировка завершена успешно!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Произошла ошибка: {ex.Message}");
        }
    }
    static List<int> MergeSortedLists(List<int[]> lists)
    {
        List<int> result = new List<int>();
        if (lists == null || lists.Count == 0)
            return result;
        PriorityQueue<HeapNode, HeapNode> minHeap =
            new PriorityQueue<HeapNode, HeapNode>(new MinHeapComparer());

        for (int i = 0; i < lists.Count; i++)
        {
            if (lists[i].Length > 0) 
            {
                HeapNode node = new HeapNode(lists[i][0], i, 0);
                minHeap.Enqueue(node, node); 
            }
        }

        while (minHeap.Count > 0)
        {

            HeapNode minNode = minHeap.Dequeue();
            result.Add(minNode.Value);

            int currentListIndex = minNode.ListIndex;         
            int nextPosition = minNode.ElementIndex + 1;       

            if (nextPosition < lists[currentListIndex].Length)
            {
                HeapNode nextNode = new HeapNode(
                    lists[currentListIndex][nextPosition],
                    currentListIndex,
                    nextPosition
                );
                minHeap.Enqueue(nextNode, nextNode);
            }
        }

        return result;
    }
}