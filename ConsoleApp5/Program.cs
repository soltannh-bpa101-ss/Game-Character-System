
using ConsoleApp5;
Warrior warrior = new Warrior("Warrior");
Archer archer = new Archer("Archer");
Mage mage = new Mage("Mage");


mage.Skills.Add(new Fireball());
archer.Skills.Add(new Heal());
warrior.Skills.Add(new PowerStrike());

Console.WriteLine("Oyun bawladi");
mage.ShowStatus();
warrior.ShowStatus();
archer.ShowStatus();
Console.WriteLine("\n");

int raund = 1;

while (mage.Health > 0 && warrior.Health > 0 )
{
    Console.WriteLine($"Raund {raund}" );

    if (mage.Health > 0)
    {
        if (mage.Mana > 0) { mage.Skills[0].UseSkill(mage, warrior); }
        else { mage.Attack(warrior); }
    }

    if (warrior.Mana > 0) { warrior.Skills[0].UseSkill(warrior, mage); }
    else { warrior.Attack(mage); }

    if (archer.Health > 0)
    {
        if (archer.Mana > 0) { archer.Skills[0].UseSkill(archer, warrior); }
        else { archer.Attack(mage); }
    }


    Console.WriteLine();
    warrior.ShowStatus();
    mage.ShowStatus();
    Console.WriteLine("\n");

    raund++; 
}


Console.WriteLine("OYUN BITDI");
if (mage.Health == 0)
{
    Console.WriteLine("Komanda Mage-i mehv  etdi");
}
else if (warrior.Health == 0)
{
    Console.WriteLine("teessuf ki mage qazandi. Warrior meglub oldu..........");
}