using System;
using System.Windows.Input;

namespace analysisOfGeometricParameters
{
    /// <summary>
    /// Реализация команды для паттерна MVVM, реализующая интерфейс ICommand.
    /// Предоставляет механизм для привязки действий из ViewModel к элементам управления в представлении.
    /// Использует делегаты для выполнения действия и проверки возможности его выполнения.
    /// Автоматически обновляет состояние доступности команды через CommandManager.
    /// </summary>
    public class WallRelayCommand : ICommand
    {
        private readonly Action<object> _exectute;
        private readonly Predicate<object> _canExecute;

        /// <summary>
        /// Событие, возникающее при изменении возможности выполнения команды.
        /// Подписывается на события CommandManager.RequerySuggested для автоматического
        /// обновления состояния доступности команды в интерфейсе пользователя.
        /// </summary>
        public event EventHandler CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
        /// <summary>
        /// Инициализирует новый экземпляр класса WallRelayCommand с указанными делегатами
        /// для выполнения действия и проверки возможности его выполнения.
        /// </summary>
        /// <param name="execute">Делегат действия, которое будет выполнено при вызове команды. Не может быть null.</param>
        /// <param name="canExecute">Делегат предиката для проверки возможности выполнения команды. Может быть null, в этом случае команда всегда доступна.</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если параметр execute равен null.</exception>
        public WallRelayCommand(Action<object> execute, Predicate<object> canExecute)
        {
            _exectute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        /// <summary>
        /// Определяет, может ли команда быть выполнена в текущий момент.
        /// Вызывает делегат canExecute, если он задан, иначе возвращает true.
        /// </summary>
        /// <param name="parameter">Параметр команды, переданный из представления.</param>
        /// <returns>true, если команда может быть выполнена; иначе false.</returns>
        public bool CanExecute(object parameter) => _canExecute?.Invoke(parameter) ?? true;

        /// <summary>
        /// Выполняет команду. Вызывает делегат execute с указанным параметром.
        /// </summary>
        /// <param name="parameter">Параметр команды, переданный из представления.</param>
        public void Execute(object parameter) => _exectute?.Invoke(parameter);
    }
}
