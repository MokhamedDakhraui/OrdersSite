using Orders.Server.Application.Cqrs.Commands;
using Orders.Server.Application.Cqrs.Queries;

namespace Orders.Server.Application.Cqrs.Dispatcher;

public interface IDispatcher
{
    Task<TResult> QueryAsync<TResult>(IQuery<TResult> query, CancellationToken token = default);

    Task<TResult> SendAsync<TResult>(ICommand<TResult> command, CancellationToken token = default);
}
