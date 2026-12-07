//Amin Torabi
//Dec 6
//It's gonna tell you about week days after giving the number of the day and month
using System.Runtime.Serialization;

Console.Clear();
Console.ForegroundColor=ConsoleColor.Red;
Console.WriteLine("Tap to start");
Console.ResetColor();
Console.ReadKey(true);
await Task.Delay(2000);
Console.Clear();
Console.ForegroundColor=ConsoleColor.Blue;
Console.WriteLine("This week days are based on 1405 solar calender");
Console.ResetColor();
await Task.Delay(2000);
try
{
    Console.ForegroundColor=ConsoleColor.Red;
    Console.Write("\nMonth: ");
    Console.ResetColor();
    var month=Convert.ToInt32(Console.ReadLine());
    Console.ForegroundColor=ConsoleColor.Red;
    Console.Write("Day: ");
    Console.ResetColor();
    var day=Convert.ToInt32(Console.ReadLine());
    if(month<=0)
        Console.WriteLine("There's no month");
    else if(month<=1)
        {
            if(day==1||day==8||day==15||day==22||day==29)
                Console.WriteLine("Saturday");
            else if(day==2||day==9||day==16||day==23||day==30)
                Console.WriteLine("Sunday");
            else if(day==3||day==10||day==17||day==24||day==31)
                Console.WriteLine("Monday");
            else if(day==4||day==11||day==18||day==25)
                Console.WriteLine("Tuesday");
            else if(day==5||day==12||day==19||day==26)
                Console.WriteLine("Wednesday");
            else if(day==6||day==13||day==20||day==27)
                Console.WriteLine("Thursday");
            else if(day==7||day==14||day==21||day==28)
                Console.WriteLine("Friday");
            else
                Console.WriteLine("There's no day");
        }
    else if(month<=2)
        {
            if(day==5||day==12||day==19||day==26)
                Console.WriteLine("Saturday");
            else if(day==6||day==13||day==20||day==27)
                Console.WriteLine("Sunday");
            else if(day==7||day==14||day==21||day==28)
                Console.WriteLine("Monday");
            else if(day==1||day==8||day==15||day==22||day==29)
                Console.WriteLine("Tuesday");
            else if(day==2||day==9||day==16||day==23||day==30)
                Console.WriteLine("Wednesday");
            else if(day==3||day==10||day==17||day==24||day==31)
                Console.WriteLine("Thursday");
            else if(day==4||day==11||day==18||day==25)
                Console.WriteLine("Friday");
            else
                Console.WriteLine("There's no day");
        }
    else if(month<=3)
        {
            if(day==2||day==9||day==16||day==23||day==30)
                Console.WriteLine("Saturday");
            else if(day==3||day==10||day==17||day==24||day==31)
                Console.WriteLine("Sunday");
            else if(day==4||day==11||day==18||day==25)
                Console.WriteLine("Monday");
            else if(day==5||day==12||day==19||day==26)
                Console.WriteLine("Tuesday");
            else if(day==6||day==13||day==20||day==27)
                Console.WriteLine("Wednesday");
            else if(day==7||day==14||day==21||day==28)
                Console.WriteLine("Thursday");
            else if(day==1||day==8||day==15||day==22||day==29)
                Console.WriteLine("Friday");
            else
                Console.WriteLine("There's no day");
        }
    else if(month<=4)
        {
            if(day==6||day==13||day==20||day==27)
                Console.WriteLine("Saturday");
            else if(day==7||day==14||day==21||day==28)
                Console.WriteLine("Sunday");
            else if(day==1||day==8||day==15||day==22||day==29)
                Console.WriteLine("Monday");
            else if(day==2||day==9||day==16||day==23||day==30)
                Console.WriteLine("Tuesday");
            else if(day==3||day==10||day==17||day==24||day==31)
                Console.WriteLine("Wednesday");
            else if(day==4||day==11||day==18||day==25)
                Console.WriteLine("Thursday");
            else if(day==5||day==12||day==19||day==26)
                Console.WriteLine("Friday");
            else
                Console.WriteLine("There's no day");
        }
    else if(month<=5)
        {
            if(day==3||day==10||day==17||day==24||day==31)
                Console.WriteLine("Saturday");
            else if(day==4||day==11||day==18||day==25)
                Console.WriteLine("Sunday");
            else if(day==5||day==12||day==19||day==26)
                Console.WriteLine("Monday");
            else if(day==6||day==13||day==20||day==27)
                Console.WriteLine("Tuesday");
            else if(day==7||day==14||day==21||day==28)
                Console.WriteLine("Wednesday");
            else if(day==1||day==8||day==15||day==22||day==29)
                Console.WriteLine("Thursday");
            else if(day==2||day==9||day==16||day==23||day==30)
                Console.WriteLine("Friday");
            else
                Console.WriteLine("There's no day");
        }
    else if(month<=6)     
        {
            if(day==7||day==14||day==21||day==28)
                Console.WriteLine("Saturday");
            else if(day==1||day==8||day==15||day==22||day==29)
                Console.WriteLine("Sunday");
            else if(day==2||day==9||day==16||day==23||day==30)
                Console.WriteLine("Monday");
            else if(day==3||day==10||day==17||day==24||day==31)
                Console.WriteLine("Tuesday");
            else if(day==4||day==11||day==18||day==25)
                Console.WriteLine("Wednesday");
            else if(day==5||day==12||day==19||day==26)
                Console.WriteLine("Thursday");
            else if(day==6||day==13||day==20||day==27)
                Console.WriteLine("Friday");
            else
                Console.WriteLine("There's no day");
        }
    else if(month<=7)      
        {
            if(day==4||day==11||day==18||day==25)
                Console.WriteLine("Saturday");
            else if(day==5||day==12||day==19||day==26)
                Console.WriteLine("Sunday");
            else if(day==6||day==13||day==20||day==27)
                Console.WriteLine("Monday");
            else if(day==7||day==14||day==21||day==28)
                Console.WriteLine("Tuesday");
            else if(day==1||day==8||day==15||day==22||day==29)
                Console.WriteLine("Wednesday");
            else if(day==2||day==9||day==16||day==23||day==30)
                Console.WriteLine("Thursday");
            else if(day==3||day==10||day==17||day==24)
                Console.WriteLine("Friday");
            else
                Console.WriteLine("There's no day");
        }
    else if(month<=8)
        {
            if(day==2||day==9||day==16||day==23||day==30)
                Console.WriteLine("Saturday");
            else if(day==3||day==10||day==17||day==24)
                Console.WriteLine("Sunday");
            else if(day==4||day==11||day==18||day==25)
                Console.WriteLine("Monday");
            else if(day==5||day==12||day==19||day==26)
                Console.WriteLine("Tuesday");
            else if(day==6||day==13||day==20||day==27)
                Console.WriteLine("Wednesday");
            else if(day==7||day==14||day==21||day==28)
                Console.WriteLine("Thursday");
            else if(day==1||day==8||day==15||day==22||day==29)
                Console.WriteLine("Friday");
            else
                Console.WriteLine("There's no day");
        }       
    else if(month<=9)
        {
            if(day==7||day==14||day==21||day==28)
                Console.WriteLine("Saturday");
            else if(day==1||day==8||day==15||day==22||day==29)
                Console.WriteLine("Sunday");
            else if(day==2||day==9||day==16|day==23||day==30)
                Console.WriteLine("Monday");
            else if(day==3||day==10||day==17||day==24)
                Console.WriteLine("Tuesday");
            else if(day==4||day==11||day==18||day==25)
                Console.WriteLine("Wednesday");
            else if(day==5||day==12||day==19||day==26)
                Console.WriteLine("Thursday");
            else if(day==6||day==13||day==20||day==27)
                Console.WriteLine("Friday");
            else
                Console.WriteLine("There's no day");
        }
    else if(month<=10)       
        {
            if(day==5||day==12||day==19||day==26)
                Console.WriteLine("Saturday");
            else if(day==6||day==13||day==20||day==27)
                Console.WriteLine("Sunday");
            else if(day==7||day==14||day==21||day==28)
                Console.WriteLine("Monday");
            else if(day==1||day==8||day==15||day==22||day==29)
                Console.WriteLine("Tuesday");
            else if(day==2||day==9||day==16||day==23||day==30)
                Console.WriteLine("Wednesday");
            else if(day==3||day==10||day==17||day==24)
                Console.WriteLine("Thursday");
            else if(day==4||day==11||day==18||day==25)
                Console.WriteLine("Friday");
            else
                Console.WriteLine("There's no day");
        }
    else if(month<=11)       
        {
            if(day==3||day==10||day==17||day==24)
                Console.WriteLine("Saturday");
            else if(day==4||day==11||day==18||day==25)
                Console.WriteLine("Sunday");
            else if(day==5||day==12||day==19||day==26)
                Console.WriteLine("Monday");
            else if(day==6||day==13||day==20||day==27)
                Console.WriteLine("Tuesday");
            else if(day==7||day==14||day==21||day==28)
                Console.WriteLine("Wednesday");
            else if(day==1||day==8||day==15||day==22||day==29)
                Console.WriteLine("Thursday");
            else if(day==2||day==9||day==16||day==23||day==30)
                Console.WriteLine("Friday");
            else
                Console.WriteLine("There's no day");
        }
    else if(month<=12)       
        {
            if(day==1||day==8||day==15||day==22||day==29)
                Console.WriteLine("Saturday");
            else if(day==2||day==9||day==16||day==23)
                Console.WriteLine("Sunday");
            else if(day==3||day==10||day==17||day==24)
                Console.WriteLine("Monday");
            else if(day==4||day==11||day==18||day==25)
                Console.WriteLine("Tuesday");
            else if(day==5||day==12||day==19||day==26)
                Console.WriteLine("Wednesday");
            else if(day==6||day==13||day==20||day==27)
                Console.WriteLine("Thursday");
            else if(day==7||day==14||day==21||day==28)
                Console.WriteLine("Friday");
            else
                Console.WriteLine("There's no day");
        }
    else
        Console.WriteLine("There's no month");
}
catch(FormatException)
{
    Console.ForegroundColor=ConsoleColor.Red;
    Console.WriteLine("Invalid input, please enter a number");
    Console.ResetColor();
}
catch(OverflowException)
{
    Console.ForegroundColor=ConsoleColor.Red;
    Console.WriteLine("Invalid input, please enter a correct amoung of number");
    Console.ResetColor();
}
catch
{
    Console.ForegroundColor=ConsoleColor.Red;
    Console.WriteLine("Invalid input, please try again");
    Console.ResetColor();
}
finally
{
    await Task.Delay(2000);
    Console.ForegroundColor=ConsoleColor.Blue;
    Console.WriteLine("\nGood luck!");
    Console.ResetColor();
}
//The whole project is done
//On Dec 7