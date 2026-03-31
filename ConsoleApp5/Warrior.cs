using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp5
{
    public class Warrior : Character
    {
        public Warrior(string name) : base(name, 100, 50, 1) { }
        public override void Attack(Character target)
        {
            base.Attack(target);
            if (this.Health > 0)
            {
                target.Health = target.Health - 9;
                Console.WriteLine(this.Name + " qilincla vurdu (9 zerbe)");
            }
        }
    }


}
