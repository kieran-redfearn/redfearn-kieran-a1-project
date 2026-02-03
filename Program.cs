Console.WriteLine("Welcome to the crumbiling caves");
Console.WriteLine("You have woken up here and can't remember how you got here");
Console.WriteLine("Not knwoing anything about your surroundings you begin to wander around the space");
Console.WriteLine("The cave is wide and there is a dripping noise echoing throughout nearby tunnels");
Console.WriteLine("There are two different tunnels you can see, one on the left and one on the right");
Console.WriteLine("do you want to enter the left tunnel or the right tunnel?");

Console.Write("> ");
String tunnelChoice = Console.ReadLine();



if (tunnelChoice == "left tunnel")
{
    Console.WriteLine("You chose to go down the left tunnel");
    Console.WriteLine("You walkthough to find another small open area but it's filled with skeletons");
    Console.WriteLine("You look around through the piles of skeletons and see something shining , it's a small dagger");
    Console.WriteLine("Do you want to pick up the dagger?");

    Console.WriteLine("> ");
    String daggerChoice = Console.ReadLine();

    if(daggerChoice == "Yes")
    {
        Console.WriteLine("You pick up the dagger and all the skeletons around you begin to rise");
        Console.WriteLine("you are only left to defend yourself with the little dagger you now hold");
        Console.WriteLine("The caves echo with your screams untill they are eventully silinced");
        Console.WriteLine("You have died");
    }
    else if (daggerChoice == "no")
    {
        Console.WriteLine("You decide not to pick up the dagger ");
        Console.WriteLine("Part of the cave collaspses infront of you and you see daylight glistne");
        Console.WriteLine("You leave the cave safley");
    }
    else
    {
        Console.WriteLine("Invalid answer , Please answer yes or no"); 

    }
  
    
    
}
else if (tunnelChoice == "right tunnel")
{
    Console.WriteLine("You chose to go in the right tunnel");
    Console.WriteLine("You find that it's a bit smaller but you manage to fit");
    Console.WriteLine("as you enter the small cavern you see something sticking out of the sand on the floor");
    Console.WriteLine("as you get closer you can see it's a chest");
    Console.WriteLine("You dig it out and place it on the ground");
    Console.WriteLine("Would you like to open the chest");

        Console.Write("> ");
    String chestCHoice = Console.ReadLine();

    if (chestCHoice == "Yes")
    {
        Console.WriteLine("You open the chest");
        Console.WriteLine("As you open the chest a spike launches into your head");
        Console.WriteLine("You died");
    }
    else if (chestCHoice == "no")
    {
        Console.WriteLine("You decide not to open the chest");
        Console.WriteLine("You start to look around the cavern");
        Console.WriteLine("as you look around the room you notice some light coming from above you");
        Console.WriteLine("you also notice a ladder hanging from the light source witg conviently placed rocks nearby");
        Console.WriteLine("You procede to climb the rocks and go up the ladder");
        

    else
    {
            Console.WriteLine("Invalid , please enter Yes or no"); 
    }
    



}
else
{
        Console.WriteLine("Invalid , Please enter right tunnel or left tunnel"); 
}
