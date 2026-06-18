/*Console.WriteLine("_[^]_");
Console.WriteLine(".(:)");
Console.WriteLine("( : )");
Console.WriteLine("******");*/

/*string a = "_";
string b = ".";
string c = "(";
string d = "*";
string e = ")";
string f = ":";
string g = "[";
string h = "]";
string i = "^";
Console.WriteLine($"{a}{g}{i}{h}{a}");
Console.WriteLine($"{b}{c}{f}{e}");
Console.WriteLine($"{c} {f} {e}");
Console.WriteLine($"{d}{d}{d}{d}{d}{d}{d}");*/

string a = "_";
string b = ".";
string c = "(";
string d = "*";
string e = ")";
string f = ":";
string g = "[";
string h = "]";
string i = "^";
Console.WriteLine("{0}{1}{2}{3}{0}", a, g, i, h);
Console.WriteLine("{0}{1}{2}{3}", b, c, f, e);
Console.WriteLine("{0} {1} {2}", c, f, e);
Console.WriteLine("{0}{0}{0}{0}{0}{0}{0}", d);
