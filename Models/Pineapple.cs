using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20._08.Models
{
    internal class Pineapple: Fruit
    {
        //public enum Vitamin
        //{
        //    VitaminE,
        //    VitaminD
        //}
        public int VitaminE { get; set; }
        public int VitaminD { get; set; }

        public override void Taste()
        {
            Console.WriteLine("tastes sour");
        }
    }
}
