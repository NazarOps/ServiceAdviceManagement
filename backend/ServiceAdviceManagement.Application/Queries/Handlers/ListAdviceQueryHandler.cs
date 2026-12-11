using ServiceAdviceManagement.Application.Abstractions;

namespace ServiceAdviceManagement.Application.Queries.Handlers;

public sealed class ListAdviceQueryHandler(AdviceReadModel readModel) : IQueryHandler<ListAdviceQuery, Page<AdviceDto>>
{
    public Task<Page<AdviceDto>> Handle(ListAdviceQuery query, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(readModel.List(query.User, query.Page, query.PageSize, query.Status));
    }
}
