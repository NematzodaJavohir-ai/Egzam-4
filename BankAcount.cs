using System;

namespace Egzam_4;

public class BankAcount
{
  public int AcounNumber{get;set;}
  public decimal Balance{get;set;}
   
   public AccountTyp accountTyp{get;set;}


   public void Withdraw(decimal amount)
    {
        try
        {
            if (amount > Balance)
            {
                Console.WriteLine("Не достаточно срдств на балансе !");
                return;

            }
            else
            {
               Balance-=amount;
               Console.WriteLine($"Sucsafefulll !!! iz vasheva balansa snyali: {amount}somoni"); 
               Console.WriteLine($"Tekushiy Balance :{Balance} ");
               Console.WriteLine("--------------------------");
            }
            
        }
        catch (Exception)
        {
            Console.WriteLine(" Ошибкааа ! ");
            throw;
        }
    }
}
 