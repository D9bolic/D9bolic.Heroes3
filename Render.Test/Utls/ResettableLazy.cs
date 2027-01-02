using System;
using System.Collections.Generic;
using System.Text;

namespace Render.Test.Utls
{
    public class ResettableLazy<T>
    {
        private readonly Func<T> _valueFactory;
        private readonly LazyThreadSafetyMode _mode;
        private Lazy<T> _lazy;

        public ResettableLazy(
            Func<T> valueFactory,
            LazyThreadSafetyMode mode = LazyThreadSafetyMode.ExecutionAndPublication)
        {
            _valueFactory = valueFactory ?? throw new ArgumentNullException(nameof(valueFactory));
            _mode = mode;
            _lazy = new Lazy<T>(_valueFactory, _mode);
        }

        public T Value => _lazy.Value;

        public bool IsValueCreated => _lazy.IsValueCreated;

        public void Reset()
        {
            var previous = Interlocked.Exchange(ref _lazy, new Lazy<T>(_valueFactory, _mode));
            if (previous.Value is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }
    }
}
