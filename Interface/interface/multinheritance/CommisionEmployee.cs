public class CommissionEmployee : IPerson, IEmployee, ICommission
{
    public string Name { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public int Age { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public string Address { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public string PhoneNumber { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public string Gender { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public int EmployeeID { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public string Department { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public decimal CommissionRate { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public decimal TotalSales { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

    public decimal CalculateCommission()
    {
        throw new NotImplementedException();
    }

    public decimal CalculateSalary()
    {
        throw new NotImplementedException();
    }

    public void displayRole()
    {
        throw new NotImplementedException();
    }
}