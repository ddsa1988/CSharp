namespace BasicInheritance.Examples.Models;

internal class Manager : Employee {
    public int StockOptions { get; set; }

    public Manager(string name, int id, double salary, EmployeePayTypeEnum payType, int stockOptions) : base(name, id,
        salary, payType) {
        StockOptions = stockOptions;
    }
}