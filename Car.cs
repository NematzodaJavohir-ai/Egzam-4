using System;

namespace Egzam_4;

public class Car
{
  public string? Brand{get; set;}
  public string?Model{get;set;}
  public int Year{get;set;}

  public Car()
    {
        
    }

  public Car(string brand,string model,int year)
    {
        Brand=brand;
        Model=model;
        Year=year;
    }

  public void Drive()
    {
        Console.WriteLine($"{Brand} {Model} is driving very fast !");
    }
}
