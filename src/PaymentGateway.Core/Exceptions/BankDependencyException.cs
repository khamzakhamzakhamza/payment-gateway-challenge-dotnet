namespace PaymentGateway.Core.Exceptions;

public class BankDependencyException(
    string message, 
    Exception? innerException = null) : Exception(message, innerException);