using CleanArchitecture.Domain.Shared.Models;
using TS.MediatR;

namespace CleanArchitecture.Application.Abstractions.Messaging;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>;
