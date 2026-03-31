using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp5
{
    public abstract class Character
    {
        private string _name;
        private int _health;
        private int _mana;
        private int _level;

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public int Level
        {
            get { return _level; }
            set { _level = value; }
        }

        public int Health
        {
            get { return _health; }
            set
            {
                if (value < 0) 
                {
                    _health = 0;
                }
                else
                {
                    _health = value;
                }
            }
        }

        public int Mana
        {
            get { return _mana; }
            set
            {
                if (value < 0) 
                {
                    _mana = 0;
                }
                else
                {
                    _mana = value;
                }
            }
        }

        public List<Skill> Skills = new List<Skill>();

        public Character(string name, int health, int mana, int level)
        {
            this.Name = name;
            this.Health = health;
            this.Mana = mana;
            this.Level = level;
        }
        public virtual void Attack(Character target)
        {
            if (this.Health == 0)
            {
                Console.WriteLine(this.Name + " oldu :(");
            }
        }

        public void ShowStatus()
        {
            Console.WriteLine(Name + " -> HP: " + Health + " | MP: " + Mana);
        }
    }
}