namespace ConsoleApp;

public class BankAccount
{
    public int AccountNumber{get;set;}
    public decimal Balance{get;set;}
    public AccountType accountType{get;set;}
    public BankAccount(){}

    public void Withdraw(decimal amount)
    {
        try
        {
            
            if(amount < Balance){
            decimal v = Balance - amount;
            Console.WriteLine(v);
            }
        }
        catch(Exception ex)
        {
            Console.WriteLine("Insufficient funds"+ex.Message);
        }
    }
}
