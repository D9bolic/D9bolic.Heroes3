using System;
using System.Collections.Generic;
using System.Text;

namespace Heroes.UI.Console.Utils
{
    public class Debouncer : IDisposable
    {
        private CancellationTokenSource? _cts;
        private readonly object _lock = new();

        public void Debounce(Action action, int milliseconds)
        {
            CancellationToken token;

            lock (_lock)
            {
                // Отменяем и очищаем предыдущую запланированную задачу
                _cts?.Cancel();
                _cts?.Dispose();

                _cts = new CancellationTokenSource();
                token = _cts.Token;
            }

            // Запускаем ожидание в фоновом потоке
            Task.Run(async () =>
            {
                try
                {
                    await Task.Delay(milliseconds, token);

                    if (!token.IsCancellationRequested)
                    {
                        action();
                    }
                }
                catch (TaskCanceledException)
                {
                    // Ожидаемое исключение при отмене предыдущего вызова — игнорируем
                }
            }, token);
        }

        public void Dispose()
        {
            lock (_lock)
            {
                _cts?.Cancel();
                _cts?.Dispose();
            }
        }
    }
}
