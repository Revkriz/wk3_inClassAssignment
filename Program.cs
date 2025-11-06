// See https://aka.ms/new-console-template for more information

string[] thingsidonotlike = [

"Being Assaulted"
,"Getting sprayed by polecats"
,"Getting struck by lightening"
,"Having to make a number 2 at work"
,"When there are little grounds of coffee in my coffee"
,"Lists of Lists"
,"Calling a List of Lists a Tuple"
,"Unproven claims of UFOs in my yard"
,"When the grass grows but it is still cold."
,"Being present during catastrophic weather"

];

Console.WriteLine("Chris does not like " + thingsidonotlike.Length + " miserable things.");
Console.WriteLine("Here are some of the things Chris does not like:");

foreach (string thingidonotlike in thingsidonotlike)
{
    Console.WriteLine($"Chris does not like...{thingidonotlike}");
}


