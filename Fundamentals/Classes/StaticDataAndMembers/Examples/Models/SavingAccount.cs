namespace StaticDataAndMembers.Examples.Models;

internal class SavingAccount {
    // Static data
    private static double CurrentInterestRate;

    // Instance-level data
    public double CurrentBalance;

    // Static constructor -> Runs only once
    static SavingAccount() {
        CurrentInterestRate = 0.04;
    }

    public SavingAccount(double balance) {
        CurrentBalance = balance;
    }

    public static void SetInterestRate(double newRate) {
        CurrentInterestRate = newRate;
    }

    public static double GetInterestRate() {
        return CurrentInterestRate;
    }

    public override string ToString() {
        return
            $"Saving Account [{nameof(CurrentBalance)} = {CurrentBalance}, {nameof(CurrentInterestRate)} = {CurrentInterestRate}]";
    }
}