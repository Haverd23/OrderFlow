namespace Order.Core.Mediator
{
    public interface IMediator
    {
        Task<TResult> SendAsync<TRequest, TResult>(TRequest request) where TRequest : IRequest<TResult>;
    }
}
