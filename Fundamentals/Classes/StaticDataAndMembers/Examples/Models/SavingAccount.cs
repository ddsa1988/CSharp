namespace StaticDataAndMembers.Examples.Models;

internal class SavingAccount {
    // Static data
    private static double _currentInterestRate;

    // Instance-level data
    public double CurrentBalance;

    // Static constructor -> Runs only once
    static SavingAccount() {
        _currentInterestRate = 0.04;
    }

    public SavingAccount(double balance) {
        CurrentBalance = balance;
    }

    public static void SetInterestRate(double newRate) {
        _currentInterestRate = newRate;
    }

    public static double GetInterestRate() {
        return _currentInterestRate;
    }

    public override string ToString() {
        return
            $"Saving Account [{nameof(CurrentBalance)} = {CurrentBalance}, {nameof(_currentInterestRate)} = {_currentInterestRate}]";
    }
}