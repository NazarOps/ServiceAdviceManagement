using ServiceAdviceManagement.Application.Abstractions;

namespace ServiceAdviceManagement.Application.Queries.Handlers;

public sealed class GetAdviceQueryHandler(AdviceReadModel readModel) : IQueryHandler<GetAdviceQuery, AdviceDto>
{
    public Task<AdviceDto> Handle(GetAdviceQuery query, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(readModel.Detail(query.Id, query.User));
    }
}
