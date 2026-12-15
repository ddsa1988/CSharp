namespace BasicInheritance.Examples.Models;

internal class SalesPerson : Employee {
    public int SalesNumber { get; set; }

    public SalesPerson(string name, int id, double salary, EmployeePayTypeEnum payType, int salesNumber) : base(name,
        id, salary, payType) {
        SalesNumber = salesNumber;
    }
}