namespace RecipApi.Application.CQRS
{
    public interface ICommandHandler <TCommand>
        where TCommand : ICommand
    {
        Task HandleAsync(TCommand command);
    }
}
