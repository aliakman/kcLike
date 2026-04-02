using CleanArchitecture.Domain.Shared.Models;
using TS.MediatR;

namespace CleanArchitecture.Application.Abstractions.Messaging;

public interface IQueryHandler<TQuery, TResponse> : IRequestHandler<TQuery, Result<TResponse>>
    where TQuery : IQuery<TResponse>;
