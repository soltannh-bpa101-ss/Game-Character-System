using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp5
{
    public class Archer : Character
    {
        public Archer(string name) : base(name, 90, 50, 1) { }
        public override void Attack(Character target)
        {
            base.Attack(target);
            if (this.Health > 0)
            {
                target.Health = target.Health - 7;
                Console.WriteLine(this.Name + " ox atdi (7 zerbe)");
            }
        }
    }
}
