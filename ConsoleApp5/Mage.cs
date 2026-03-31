using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp5
{
    public class Mage : Character
    {
        public Mage(string name) : base(name, 200, 100, 1) { }
        public override void Attack(Character target)
        {
            base.Attack(target);
            if (this.Health > 0)
            {
                target.Health = target.Health - 12;
                Console.WriteLine(this.Name + " zerbe endirdi (12 zerbe)");
            }
        }
    }
}
