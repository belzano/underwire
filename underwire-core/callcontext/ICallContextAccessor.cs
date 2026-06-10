// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Core.CallContext;

using System.Security.Claims;

public abstract class ICallContextAccessor
{
    public event Action<Dictionary<string, IEnumerable<string?>>?>? ContextInitializationContribution;
    public event Action? ContextResetContribution;

    public abstract bool HasActiveContext();

    public T? GetData<T>(string name)
    {
        if (!this.TryGetData(name, out T? result))
            return default(T);

        return result;
    }

    public abstract bool TryGetData<T>(string name, out T? data);

    public abstract void SetData(string name, object data);

    public abstract void RemoveData(string name);

    public abstract ClaimsPrincipal User { get; }

    public abstract CancellationToken RequestAborted { get; }

    public void CollectContextInitializationContribution(Dictionary<string, IEnumerable<string?>>? headers)
    {
        this.ContextInitializationContribution?.Invoke(headers);
    }

    public void Reset()
    {
        this.ContextResetContribution?.Invoke();
    }
}
