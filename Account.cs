namespace HTDarsi15;

public class Account
{

    public string Name { get; set; }
    public double Balance { get; private set; }

    public Account(double havval, string name)
    {
        Balance = havval;
        Name = name;
    }
    public void Withdraw(double amount)
    {
        Balance -= amount;
    }

    public void Deposit(double hvorid)
    {
        Balance += hvorid;
    }

    public double GetHisob()
    {
        return Balance;
    }
    public override string ToString()
    {
        return Name + " balance: " + Balance;
    }
}



