class Transaction
{
    public int Amount;
    public string Category;
    public string Payee;
    public Transaction(int amount, string category, string payee)
    {
        Amount = amount;
        Category = category;
        Payee = payee;
    }

    public void Edit(int amount, string category, string payee)
    {
        Amount = amount;
        Category = category;
        Payee = payee;
    }
}