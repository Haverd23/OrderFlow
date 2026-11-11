namespace Order.Core.Mediator
{
    public interface IRequestHandler<TRequest, TResult>
    {
        Task<TResult> HandleAsync(TRequest request);
    }
}
