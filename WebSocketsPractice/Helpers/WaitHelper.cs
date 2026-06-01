namespace WebSocketPractice.Helpers
{
    public static class WaitHelper
    {
        public static async Task<T> WaitWithTimeout<T>(this Task<T> task, int milliseconds)
        {
            var completed = await Task.WhenAny(task, Task.Delay(milliseconds));
            if (completed != task)
                throw new TimeoutException($"Timeout after {milliseconds}ms");
            return await task;
        }
    }
}
