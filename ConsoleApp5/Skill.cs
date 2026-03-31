using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp5
{
    public abstract class Skill
    {
        public string SkillName;
        public abstract void UseSkill(Character user, Character target);
    }
}
