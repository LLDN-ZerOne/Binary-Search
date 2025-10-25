using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Binary_Search
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] Array = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, };
            int find = BinarySearch(Array, 9);
            if(find==-1) Console.WriteLine("Your Number Not Found");
            else Console.WriteLine("Number Found : "+find);
        }
        static int BinarySearch(int[] a,int x)
        {
            int high; int low; int mid;
            low = 0;high = a.Length -1; 
            while (low <= high)
            {
                mid = (low + high) / 2;
                if(x > a[mid]) low = mid+1;
               else if(x < a[mid])high = mid-1;
                else return mid;
            }
            return -1;
        }
    }
}
