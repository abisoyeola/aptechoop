public interface IEmployee
{
    int EmployeeID { get; set; }
    string Department { get; set; }
    decimal CalculateSalary();

}