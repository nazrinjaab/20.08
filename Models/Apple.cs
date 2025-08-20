using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20._08.Models
{
    internal class Apple: Fruit
    {
        //public enum Vitamin
        //{
        //    VitaminA,
        //    VitaminB
        //}
        public int  VitaminA {  get; set; }
        public int  VitaminB {  get; set; }

        
        public override void Taste()
        {
            Console.WriteLine("tastes sweet");
        }
        
    }
}
