using Aurora.Api;
using Metalama.Framework.Aspects;
using Metalama.Framework.Code;
using System;
using System.Text;

public class LogAttribute : OverrideMethodAspect
{
    public override dynamic? OverrideMethod()
    {
        var parameters = meta.Target.Method.Parameters;
        var sb = new StringBuilder();

        foreach (var p in parameters)
        {
            if (sb.Length > 0) sb.Append(", ");
            sb.Append($"{p.Name}:{p.Value}");
        }

        string paramInfo = sb.Length > 0 ? $" ({sb})" : "";

        Logger.I($"[Start] {meta.Target.Method.Name}{paramInfo}");

        try
        {
            var result = meta.Proceed();

            Logger.I($"[End] {meta.Target.Method.Name}{paramInfo}");

            return result;
        }
        catch (Exception e)
        {
            Logger.E($"[Exception] {meta.Target.Method.Name}: {e.Message}{paramInfo}");
            throw;
        }
    }
}