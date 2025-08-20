using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20._08.Models
{
    internal class Orange: Fruit
    {
        //public enum Vitamin
        //{
        //    VitaminC
        //}
        public int VitaminC { get; set; }
        


        public override void Taste()
        {
            Console.WriteLine("tastes watery");
        }

    }
}
