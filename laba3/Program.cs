//int sum = 0;
//for (int i = 1; i <= 10; i++)
//{
//    sum += i;
//}
//Console.WriteLine($"cум: {sum}");
//int i = 10;
//do{
//    Console.WriteLine(i);
//    i--;
//}
//while (i > 0);
//int j = -1;
//while (j > 0)
//{
//    Console.WriteLine(j);
//    j--;
//}
//foreach ( char i in "Hello world")
//{
//    Console.WriteLine(i);
//}
//for (int i = 0; i < 9; i++)
//{
//    if (i == 5)
//        break;
//    Console.WriteLine(i);
//}
//for (int i=1; i<10; i++) { 
//for (int j=1; j<10; j++)
//    {
//        Console.WriteLine($"{i*j}\t");
//    }
//    Console.WriteLine();
//string? input;
//Console.WriteLine("добро пожаловать в эхо-чат напиши что нибудь( или выход для завершения): ");
//while (true) {
//    Console.Write("> ");
//    input=Console.ReadLine();
//    if (input == null)
//        continue;
//    if (input.ToLower() == "выход")
//    {
//        Console.WriteLine("до встречи!");
//        break;
//    }
//    Console.WriteLine($"вы сказали: {input}");

//DayOfWeek today = DayOfWeek.Friday;
//Console.WriteLine(today);

//DayOfWeek day = DayOfWeek.Saturday;
//switch (day)
//{
//    case DayOfWeek.Saturday:
//    case DayOfWeek.Sunday:
//        Console.WriteLine("выходной");
//        break;
//    default:
//        Console.WriteLine("будний день");
//        break;
//}
//enum DayOfWeek
//{
//    Monday,
//    Tuesday,
//    Wednesday,
//    Thursday,
//    Friday,
//    Saturday,
//    Sunday 
//}
//var times = Enum.GetValues(typeof(TimeOfDay));
//var heroes = Enum.GetValues(typeof(Hero));
//for (int i = 0; i< times.Length; i++)
//{
//    TimeOfDay time = (TimeOfDay)times.GetValue(i);
//    Console.WriteLine($"\nВремя сейчас: {time} ");
//    for (int j = 0; j < heroes.Length; j++)
//    {
//        Hero h = (Hero)heroes.GetValue(j);
//        Console.WriteLine($"{h} - ");
//        switch (time)
//        {
//            case TimeOfDay.Утро:
//                Console.WriteLine(h switch
//                {
//                    Hero.воин => "делает зарядку с мечом",
//                    Hero.маг => "заваривает зелья",
//                    Hero.вор => "крадется по базару", _=>"ничего не делает"
//                });
//                break;
//            case TimeOfDay.День:
//                Console.WriteLine(h switch
//                {
//                    Hero.воин => "тренируется на арене",
//                    Hero.маг => "изучает древние книги",
//                    Hero.вор => "прячется в тенях", _=>""
//                });
//                break;
//            case TimeOfDay.Вечер:
//                Console.WriteLine(h switch
//                {
//                    Hero.воин => "ест мясо у костра",
//                    Hero.маг => "создает магический щит",
//                    Hero.вор => "планирует налет", _=> ""
//                });
//                break;
//            case TimeOfDay.Ночь:
//                Console.WriteLine(h switch
//                {
//                    Hero.воин => "спит в палатке",
//                    Hero.маг => "медитирует под луной",
//                    Hero.вор => "лезет в чужой дом",
//                    _ => ""
//                });
//                break;
//        }
//    }
//}
//enum Hero { воин, маг, вор}
//enum TimeOfDay { Утро, День, Вечер, Ночь}
