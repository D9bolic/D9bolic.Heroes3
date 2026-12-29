using System.ComponentModel;
using System.Linq.Expressions;

namespace Heroes.Core.Logic
{
    public interface IAbstractNorifier<TChild> : INotifyPropertyChanged
    {
        public void OnPropertyChanged<T>(Expression<Func<TChild, T>> propertyExpression);
    }


    public abstract class NotifierBase<TChild> : IAbstractNorifier<TChild>
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnPropertyChanged<T>(Expression<Func<TChild, T>> propertyExpression)
        {
            if (propertyExpression == null)
                throw new ArgumentNullException(nameof(propertyExpression));

            var member = propertyExpression.Body as MemberExpression
                ?? (propertyExpression.Body as UnaryExpression)?.Operand as MemberExpression;

            if (member == null)
                throw new ArgumentException("Propety shall be seelcted", nameof(propertyExpression));

            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(member.Member.Name));
        }

        public virtual void Dispose() { }
    }
}