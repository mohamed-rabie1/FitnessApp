namespace FitnessApp.Shared.Cqrs;

public interface ICommand;

public interface ICommand<out TResponse>;
