using System;
namespace B1taskRashad
{
    class Program
    {
        static void Main(string[] args)
        {
            // input variables
            int k = 0;  // this is the number of the rectangle-shaped areas
            int totalArea = 0; // totalArea

            // input validation for the number of rectangle-shaped areas - k
            do
            {
                // prompting the user to input K 
                k = Convert.ToInt32(Console.ReadLine());
            } while (!(k >= 1 && k <= 100));

            int[] widths = new int[k];
            int[] lengths = new int[k];

            // getting inputs for K number of farms
            // input: width length
            for (int i = 0; i < k; i++)
            {

                int width, length;

                // input validations for width and length of each farm area
                do
                {
                    string inputs = Console.ReadLine();
                    width = Convert.ToInt32(inputs.Split(" ")[0]);
                    length = Convert.ToInt32(inputs.Split(" ")[1]);
                } while (!(width >= 1 && width <= 100) && !(length >= 1 && length <= 100));

              

                widths[i] = width;
                lengths[i] = length;
                totalArea += (widths[i] * lengths[i]);
            }
            Console.WriteLine(totalArea);
        }
    }
}