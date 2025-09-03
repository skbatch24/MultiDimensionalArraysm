using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiDimensionalArraysm
{
    /*
     * Multi-dimensional arrays are arrays of arrays, allowing you to create a grid-like structure.
     * They can be two-dimensional (like a matrix) or have more dimensions.
     * Multi-dimensional arrays are useful for representing data in a structured way, such as in games, simulations, or mathematical computations.
     * Here is an example of how to declare, initialize, and access elements in a two-dimensional array:
     * ```csharp
     * // Declare and initialize a 2D array
     * Representing collection of elements in matrix 
format is called as Multidimensional array.
Multi dimensional array is a collection of
rows and collection of columns.
syntax to declare multi dimensional array.
<datatype>[,] <array>=new <datatype>[size,size];
num of rows,no of columns.
    a.getlength(0)-->rows
    it will return no of rows with in multi dimensional array.
    a.getlength(1)-->columns
    it will return no of columns with in multi dimensional array.

     * 
     */
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] a=new int[3,4] { { 1, 2, 3, 4 }, { 5, 6, 7, 8 }, { 9, 10, 11, 12 } };
            for(int i=0;i<a.GetLength(0);i++)
            {
                for(int j=0;j<a.GetLength(1);j++)
                {
                    Console.Write(a[i,j]+" ");
                }
                Console.WriteLine();
            }
        }
    }
}
