using System;
using Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Persistence;

namespace Application.Activities.Queries;

public class GetActivityList
{
  public class Query : IRequest<List<Activity>> { }
  public class Handler(AppDbContext context, ILogger<GetActivityList> logger) : IRequestHandler<Query, List<Activity>>
  {

    public async Task<List<Activity>> Handle(Query request, CancellationToken cancellationToken)
    {
      try
      {
        // working of cancellation token , when to use , only for long running queries
        for (int i = 0; i < 10; i++)
        {
          cancellationToken.ThrowIfCancellationRequested();
          await Task.Delay(1000, cancellationToken);
          logger.LogInformation($"Task {i} has completed");
        }
      }
      catch (System.Exception)
      {
        logger.LogInformation("Task was cancelled");
        throw;

      }
      return await context.Activities.ToListAsync(cancellationToken);
    }
  }
}
