public interface IPerson
{
    string Name { get; set; }
    int Age { get; set; }
    string Address { get; set; }
    string PhoneNumber { get; set; }
    string Gender { get; set; }
    void displayRole();
}