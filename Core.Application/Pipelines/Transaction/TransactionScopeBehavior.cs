using Core.Persistence.Repositories;
using MediatR;
using System.Transactions;

namespace Core.Application.Pipelines.Transaction;

public class TransactionScopeBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest: IRequest<TResponse>, ITransactionalRequest
{
    private readonly IUnitOfWork _unitOfWork;

    public TransactionScopeBehavior(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        using TransactionScope transactionScope = new(TransactionScopeAsyncFlowOption.Enabled);
        TResponse response;
        try
        {
            response = await next();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            transactionScope.Complete();
        }
        catch
        {
            transactionScope.Dispose();
            throw;
        }
        return response;
    }
}
