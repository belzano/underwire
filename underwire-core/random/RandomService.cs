// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Core.Random;

using Microsoft.Extensions.Logging;
using System;
using Underwire.Core.CallContext;
using Underwire.Core.Extensions;

public class RandomService : IRandomService
{
    private readonly ILogger<RandomService> logger;

    private readonly ICallContextAccessor callContextAccessor;

    public RandomService(
        ILogger<RandomService> logger,
        ICallContextAccessor callContextAccessor)
    {
        this.logger = logger;
        this.callContextAccessor = callContextAccessor;
    }

    public Random GetRandom()
    {
        return this.callContextAccessor.GetData<Random>(CallContextDataType.TransactionRandom).Ensure();
    }
}

