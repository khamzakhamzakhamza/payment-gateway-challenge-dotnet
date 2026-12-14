namespace PaymentGateway.Core.Exceptions;

public class BankRejectedRequestException(
    string message, 
    Exception? innerException = null) : Exception(message, innerException);
