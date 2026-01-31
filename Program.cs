
using Egzam_4;
/*
//Egzamtask----4

var car = new Car ("Mercedes","cls",2000);
car.Drive();
var car2=new Car()
{
    Brand="BMW",
    Model="X7",
    Year=1999
};
car2.Drive();
*/
//TAskk-5
/*
var rectangle =new Rectangle(12,35);
Console.WriteLine($"Area- {rectangle.GetArea()}");
var circle =new Circle(50);
Console.WriteLine($"Area of Circle- {circle.GetArea()}");
*/
//TAsk---------6
/*
try
{
    Console.Write("Please enter any number: ");
    int a= Convert.ToInt32(Console.ReadLine());
    
}
catch (Exception ex)
{
    Console.WriteLine("Invalid input, please enter a number!"+ex.Message);
    throw;
}
*/
//Task-------------7
/*
void PrintStatus(Orderstatus orderstatus)
{
    switch (orderstatus)
    {
        case Orderstatus.Peding:
        Console.WriteLine("this is Peding");
        break;
        case Orderstatus.Delivered:
        Console.WriteLine("This is Dleivered");
        break;
        case Orderstatus.Processing:
        Console.WriteLine("This is Processing");
        break;
        case Orderstatus.Shipped:
        Console.WriteLine("This is Shiped");
        break;

    }
}
PrintStatus(Orderstatus.Peding);
PrintStatus(Orderstatus.Delivered);
PrintStatus(Orderstatus.Processing);
PrintStatus(Orderstatus.Shipped);
*/
//TAsk--------------------------8
/*
var acount1= new BankAcount()
{
    AcounNumber=1,
    Balance=2000.0m,
    accountTyp=AccountTyp.Cheking
};
var acount2= new BankAcount()
{
    AcounNumber=2,
    Balance=1000.0m,
    accountTyp=AccountTyp.Savings
};
acount1.Withdraw(3000.0m);
acount1.Withdraw(1000.0m);
acount2.Withdraw(5000.0m);
acount2.Withdraw(500.0m);
*/
/*  -----------------------SAvoooooooooloooooooo----------------------------------------------


Encapsulation это :
Это сделат обезопасит реализаци класов и дат доступ для них толко
через методи и свойства Просто скритые внутреной деталности класса!
Вот например ниже ми исползовали Инкапсуляцию и наши дание безопасни
Приватным делают с помощю модификатора "private" или проста
оставляют пустим сам будет приватним
Например:

public class Bank
{
    private decimal _balance;
    private int _acountnumber;

    public Bank(decimal balance,int acountnumber)
    {
        _acountnumber=acountnumber;
        _balance=balance;
    }
}
---------------------------------------------------------------
Палиморфизм это :
Коогда ми исползуем палиморфизм ми не добавляем ни чего нового
проста палиморфизм нам говорит что сделай так чтобы код ьил чистим
и гибким и не повторялся . Чтобы его исползоват 
у нас ест 2 выбора или с помошю "virtual" "overide" 
или исползуют абтракцию
-------------------------------------------------------

Абстракция это :
Абстракция в аснавном скривает так говорим логику реализацию
паказывает имено то  что необходимо делат  

--------------------------------------------------------

Наследование:

Это когда один клас наследунт от другого класса его 
функциональност , клас который даёт наследие називайт родителски
даёт все чтое ест дочерям т Плюс в том что наш код станет чистим 
гибким и не повторяетсяя
---------------------------------------------------------------------------
Try cath :
В С#  ест Exсeption Handling это оброботка ошибок
и посогает чтобы наш код во время роботы не умер аварийно 
и  для этого нам помогут Try cath finalyy
внутри try ми напишем логикку  если будет ошибка cath
автооматически поймает его это в оснавном для самого праграмиста чтобы
он не заблуждался
Finalyy работает не смотря на ошибка автоматическииии
и для освобождение ресурсоввв
----------------------------------------------------------------

Enuum:
это перечисленние именованных констант 
удобно для утулити например стаж опот месяци недели
помогает чтобы наш код стал читим и удобн самое главное для нассс 

*/


