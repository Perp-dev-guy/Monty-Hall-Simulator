Random rando = new Random();

string parseWithCommas(int input) {
    string s = "";
    string parsed = input.ToString();
    int digits = Convert.ToInt32(Math.Floor(Math.Log10(Convert.ToSingle(input))))+1;
    int offset = digits % 3;
    offset = offset == 0 ? 3 : offset;
    s = parsed.Substring(0,offset);
    if (digits < 4) { return s; }
    for (int i = 1; i <= (digits - offset) / 3; i++)
    {
        s += ',' + string.Concat(parsed.AsSpan((offset + 3 * (i-1)),3).ToString());
    }
    return s;
}

string s = """
     MONTY HALL PROBLEM SIMULATOR (by Perp)
        ╔════╗  ╔════╗  ╔════╗
        ║    ║  ║    ║  ║    ║
        ║   o║  ║   o║  ║   o║
        ║    ║  ║    ║  ║    ║
        ╚════╝  ╚════╝  ╚════╝
        

    """;

if (args[0]=="nc") { s.Replace("(by Perp)", ""); }
Console.WriteLine(args[0]);

string helpMsg = $"""
   ╔════════════════════════════════════════════════════════════════════════════════════════╗
   ║                                       Help Menu!                                       ║
   ║                                                                                        ║
   ║  /r to run simulation!                                                                 ║
   ║  /s to toggle switch! (default is staying with first option)                           ║
   ║  /t ___ to set amount of tests! (default is 1000 and must follow 9<___<2,147,483,647)  ║
   ║  /list to show all of the variables and values that have and can be set!               ║
   ╚════════════════════════════════════════════════════════════════════════════════════════╝
   """;

int amount = 1000;
bool switched = false;
string sw = switched ? "switching from" : "staying with";

void runsim() {
    int result = 0;
    for (int i = 0; i < amount; i++)
    {
        int car = rando.Next(1, 4);

        int first = rando.Next(1, 4);

        int openedDoor;

        if (car == first) { int randcombo = (rando.Next(0, 2) + first + 1); openedDoor = (randcombo + (randcombo - first - 1)) % 3 + 1; } else { openedDoor = (6 - (car + first)); }

        int second;
        if (switched) { second = (6 - (openedDoor + first)); } else { second = first; }

        if (car == second) { result++; }
    }

    sw = switched ? "switching from" : "staying with";
    Console.WriteLine($"\n\n{parseWithCommas(result)}/{parseWithCommas(amount)} was won when {sw} the first door\nSo that would be {((Convert.ToSingle(result) / Convert.ToSingle(amount))*100).ToString("0.##")}%");
}

Console.WriteLine(s); //show the startup message

while (true)
{
    string line = Console.ReadLine();
    switch (line)
    {
        case "/r":
            Console.Clear();
            Console.WriteLine(s);
            runsim();
            break;

        case "/s":
            switched = !switched;
            sw = switched ? "switching from" : "staying with";
            Console.Clear();
            Console.WriteLine(s);
            Console.WriteLine($"\n\nYou are now {sw} the current door!");
            break;            

        case "/list" or "/l":
            {
                string vars = $"""
                    {parseWithCommas(amount)} tests
                    {(switched ? "switching from" : "staying with")} the first choice
                    """;
                Console.Clear();
                Console.WriteLine(s+vars);
            }
            break;

        default:
            if (line.StartsWith("/t")) {
                try
                {
                    string jel = line.Replace("/t", "").Replace(",",""); ; if (jel == string.Empty) { Console.WriteLine("Type a number following the /t___ (___ being your number of tests)!"); }
                    ; int p = Int32.Parse(jel);
                    if (p > 9)
                    {
                        amount = p;
                        Console.Clear();
                        Console.WriteLine($"{s}\nNow it will run {parseWithCommas(p)} tests!\n\nDo '/r' to run these tests or '/list' to view the variable you just set!");
                    }
                    else { Console.WriteLine("Number below 10 and will default to 1,000 instead."); amount = 1000; }
                }
                catch (Exception e) { Console.WriteLine(e.Message); }
                break;
            }
            Console.Clear();
            Console.WriteLine(s + "\n\n" + helpMsg);
            break;
    }
    Console.Write("\n\nPress any key to continue...");
    Console.ReadKey();
    Console.Clear();
    Console.WriteLine(s);
}