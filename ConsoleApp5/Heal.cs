using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp5
{
    public class Heal : Skill
    {
        public Heal() { SkillName = "Heal"; }
        public override void UseSkill(Character user, Character target)
        {
            if (user.Mana >= 10)
            {
                user.Mana = user.Mana - 5;
                target.Health = target.Health + 15; 
                Console.WriteLine(user.Name + " " + SkillName + " atdi " + target.Name + " 15 can qazandi");
            }
            else { Console.WriteLine(user.Name + "  mana yoxdu"); }
        }
    }
}
