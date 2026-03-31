using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp5
{
    public class Fireball : Skill
    {
        public Fireball() { SkillName = "Fireball"; }
        public override void UseSkill(Character user, Character target)
        {
            if (user.Mana >= 10)
            {
                user.Mana = user.Mana - 15;
                target.Health = target.Health - 15; 
                Console.WriteLine(user.Name + " " + SkillName + " atdi " + target.Name + " 15 can itirdi.");
            }
            else { Console.WriteLine(user.Name + " mana yoxdu"); }
        }
    }
}
