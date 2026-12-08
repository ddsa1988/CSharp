namespace Encapsulation.Examples.Models;

internal class SavingAccount {
    // Static data
    private static double _currentInterestRate;

    // Instance-level data
    private double _currentBalance;

    // Static constructor -> Runs only once
    static SavingAccount() {
        _currentInterestRate = 0.04;
    }

    public SavingAccount(double balance) {
        _currentBalance = balance;
    }

    // Static property
    public static double CurrentInterestRate {
        get => _currentInterestRate;
        set {
            if (value < 0) {
                throw new ArgumentOutOfRangeException(nameof(value), "Interest rate must be greater than zero.");
            }

            _currentInterestRate = value;
        }
    }

    // Instance-level property
    public double CurrentBalance {
        get => _currentBalance;
        set {
            if (value < 0) {
                throw new ArgumentOutOfRangeException(nameof(value), "Balance must be greater than zero.");
            }

            _currentBalance = value;
        }
    }

    public override string ToString() {
        return
            $"Saving Account [{nameof(CurrentBalance)} = {CurrentBalance}, {nameof(_currentInterestRate)} = {_currentInterestRate}]";
    }
}