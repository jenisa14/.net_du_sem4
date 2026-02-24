using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test3
{
    internal class MatrixDiagonalSum
    {
        //public class Program
        
            public void display()
           
            //public static void Main(string[] args)
            {
                // Get matrix dimensions from the user
                Console.Write("Enter the dimension of the square matrix (n x n): ");
                int n = int.Parse(Console.ReadLine());
                // Initialize the matrix
                int[,] matrix = new int[n, n];
                // Get matrix elements from the user
                Console.WriteLine("Enter the elements of the matrix:");
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        Console.Write($"Element at position ({i + 1},{j + 1}): ");
                        matrix[i, j] = int.Parse(Console.ReadLine());
                    }
                }
                // Call the method to calculate the diagonal sum
                int diagonalSum = CalculateDiagonalSum(matrix, n);
             
            // Print the result
            Console.WriteLine($"The sum of the diagonal elements is: {diagonalSum}");
            }
            // Method to calculate the sum of the diagonal elements
            public static int CalculateDiagonalSum(int[,] matrix, int size)
            {
                int sum = 0;
                for (int i = 0; i < size; i++)
                {
                    // Add the primary diagonal element
                    sum += matrix[i, i]; // primary diagonal (top-left to bottom-right)
                }
                return sum;
            }
        }
    }


