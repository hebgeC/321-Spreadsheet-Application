using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HW2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            RunDistinctIntegers();
        }

        /// <summary>
        /// runs the 3 meathods for finding distinct integers with randomly genertes list of 10,000 numbers
        /// </summary>
        public static void RunDistinctIntegers()
        {

            Random randomNumber = new Random();
            List<int> nums = new List<int>();

            for ( int i = 0; i < 10000; i++)
            {
                nums.Add(randomNumber.Next(0, 20000));
            }
        }
        /// <summary>
        /// uses HashSet to determin count of unique elements
        /// </summary>
        /// <param name="nums"></param>
        /// <returns>Number of distinct elements</returns>
        private static int HashMethod(List<int> nums)
        {
            HashSet<int> distinctIntegers = new HashSet<int>();
            
            for (int i = 0; i < nums.Count; i++)
            {
                distinctIntegers.Add(nums[i]);
            }
            return distinctIntegers.Count();
        }

        /// <summary>
        /// Compars each element in list with other elements. removes duplicates
        /// </summary>
        /// <param name="nums"></param>
        /// <returns>Number of distinct elements</returns>
        public static int InPlaceMethod(List<int> nums)
        {
            // compare each element to each element
            for (int i = 0; i < nums.Count; i++)
            {
                for (int j = nums.Count - 1; j > 0; j--) // j starts at end of list so as to remove i last
                {
                    // remove duplicate occurences
                    if (nums[i] == nums[j])
                    {
                        nums.RemoveAt(j);
                    }
                }
            }

            return nums.Count;
        }















        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
