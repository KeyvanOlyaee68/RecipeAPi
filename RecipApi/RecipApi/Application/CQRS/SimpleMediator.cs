namespace RecipApi.Application.CQRS;
using Microsoft.Extensions.DependencyInjection;

    public class SimpleMediator
    {
        private readonly IServiceProvider _provider;
        public SimpleMediator(IServiceProvider provider) => _provider = provider;


        public async Task SendAsync<TCommand>(TCommand command) where TCommand : ICommand
        {
            var handler = _provider.GetService<ICommandHandler<TCommand>>();
            if (handler == null) throw new InvalidOperationException($"No handler for command {typeof(TCommand).Name}");
            await handler.HandleAsync(command);
        }


        public async Task<TResult> QueryAsync<TQuery, TResult>(TQuery query) where TQuery : IQuery<TResult>
        {
            var handler = _provider.GetService<IQueryHandler<TQuery, TResult>>();
            if (handler == null) throw new InvalidOperationException($"No handler for query {typeof(TQuery).Name}");
            return await handler.HandleAsync(query);
        }

    }

