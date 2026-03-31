using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp5
{
    public class PowerStrike : Skill
    {
        public PowerStrike() { SkillName = "Power Strike"; }
        public override void UseSkill(Character user, Character target)
        {
            if (user.Mana >= 5)
            {
                user.Mana = user.Mana - 5;
                target.Health = target.Health - 15; 
                Console.WriteLine(user.Name + " " + SkillName + " vurdu " + target.Name + " 15 can itirdi.");
            }
            else { Console.WriteLine(user.Name + "  mana yoxdu"); }
        }
    }
}
