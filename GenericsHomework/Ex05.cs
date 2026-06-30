/*
 Retry Executor
   Implement this method:
   public static Result<T> Execute<T>(Func<T> operation, int maxAttempts, Func<Exception, bool>? shouldRetry = null)

   Goal:
   * Run operation until success or attempts are exhausted.
   * On success: return result with Success=true , Value , and Attempts .
   * On final failure: return Success=false , Error , and Attempts .
   * Use shouldRetry to decide whether to continue after an exception.
 Expected result: operation that fails twice then succeeds returns Success=true , Attempts=3 , and final value.
 */
 
public class Result<T>
{
    public bool Success { get; private set; }
    public T? Value { get; private set; }
    public Exception? Error { get; private set; }
    public int Attempts { get; private set; }

    private Result() { }

    public static Result<T> Ok(T value, int attempts)
    {
        return new Result<T>
        {
            Success = true,
            Value = value,
            Attempts = attempts
        };
    }

    public static Result<T> Fail(Exception error, int attempts)
    {
        return new Result<T>
        {
            Success = false,
            Error = error,
            Attempts = attempts
        };
    }
}

public static class RetryExecutor
{
    public static Result<T> Execute<T>(
        Func<T> operation,
        int maxAttempts,
        Func<Exception, bool>? shouldRetry = null)
    {
        Exception? lastError = null;

        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                T value = operation();
                return Result<T>.Ok(value, attempt);
            }
            catch (Exception ex)
            {
                lastError = ex;

                bool canRetry = shouldRetry == null || shouldRetry(ex);
                bool attemptsRemaining = attempt < maxAttempts;

                if (!canRetry || !attemptsRemaining)
                {
                    return Result<T>.Fail(ex, attempt);
                }
            }
        }
        
        return Result<T>.Fail(lastError!, maxAttempts);
    }
}