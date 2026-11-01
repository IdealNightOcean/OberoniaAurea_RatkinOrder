using OberoniaAurea.RatkinOrder.Utility;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Verse;

namespace OberoniaAurea.RatkinOrder;

/// <summary>
/// AI 异步请求的统一追踪与主线程调度入口。
/// 需要“启动后不等待”的请求必须通过 <see cref="Start"/> 注册，由本管理器负责取消与资源清理；
/// 网络结果只能经 <see cref="PostToMainThread"/> 投递回 RimWorld 主线程后处理。
/// </summary>
public static class AIRequestManager
{
    private sealed class RequestEntry
    {
        public string RequestName;
        public CancellationTokenSource Cts;
        /// <summary>请求归属的地图；为 null 表示属于整个存档（不随单个地图移除而取消）。</summary>
        public Map OwnerMap;
    }

    private static readonly Dictionary<long, RequestEntry> activeRequests = [];
    private static readonly ConcurrentQueue<Action> mainThreadActions = new();
    private static long nextRequestId;

    /// <summary>
    /// 注册并启动一个不等待结果的异步请求。请求体在主线程同步执行至首个 await。
    /// </summary>
    /// <param name="requestName">请求名称，用于日志定位。</param>
    /// <param name="requestBody">请求体，必须使用传入的取消令牌。</param>
    /// <param name="ownerMap">
    /// 请求归属的地图。地图被移除或玩家离开该地图时，只取消归属它的请求；
    /// null 表示存档级请求，不随任何单个地图变化而取消（存档、返回菜单、退出应用仍会批量取消）。
    /// </param>
    public static void Start(string requestName, Func<CancellationToken, Task> requestBody, Map ownerMap = null)
    {
        if (requestBody is null)
            return;

        RequestEntry entry = new()
        {
            RequestName = requestName,
            Cts = new CancellationTokenSource(),
            OwnerMap = ownerMap
        };

        long requestId;
        lock (activeRequests)
        {
            requestId = ++nextRequestId;
            activeRequests[requestId] = entry;
        }

        _ = RunRequestAsync(requestId, entry, requestBody);
    }

    private static async Task RunRequestAsync(long requestId, RequestEntry entry, Func<CancellationToken, Task> requestBody)
    {
        try
        {
            await requestBody(entry.Cts.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            // 正常取消，静默处理。
        }
        catch (Exception ex)
        {
            Log.Warning($"[OARO] AI请求“{entry.RequestName}”执行失败：{ex.Message}\n{ex.StackTrace}");
        }
        finally
        {
            Complete(requestId, entry);
        }
    }

    private static void Complete(long requestId, RequestEntry entry)
    {
        lock (activeRequests)
        {
            activeRequests.Remove(requestId);
        }
        entry.Cts.Dispose();
    }

    /// <summary>
    /// 批量取消所有活跃请求，并清空尚未执行的主线程回调。
    /// 迟到的网络结果不会再对游戏状态产生任何影响。
    /// </summary>
    /// <param name="reason">取消原因，仅用于日志。</param>
    public static void CancelAll(string reason)
    {
        RequestEntry[] entries;
        lock (activeRequests)
        {
            if (activeRequests.Count == 0)
            {
                entries = [];
            }
            else
            {
                entries = new RequestEntry[activeRequests.Count];
                activeRequests.Values.CopyTo(entries, 0);
            }
        }

        CancelEntries(entries, reason);

        while (mainThreadActions.TryDequeue(out _)) { }
    }

    /// <summary>
    /// 仅取消归属指定地图的请求。多地图游戏下不会影响其他地图或存档级请求。
    /// </summary>
    /// <param name="map">目标地图。</param>
    /// <param name="reason">取消原因，仅用于日志。</param>
    public static void CancelForMap(Map map, string reason)
    {
        if (map is null)
            return;

        RequestEntry[] entries;
        lock (activeRequests)
        {
            int count = 0;
            foreach (RequestEntry entry in activeRequests.Values)
            {
                if (ReferenceEquals(entry.OwnerMap, map))
                    count++;
            }

            if (count == 0)
                return;

            entries = new RequestEntry[count];
            int index = 0;
            foreach (RequestEntry entry in activeRequests.Values)
            {
                if (ReferenceEquals(entry.OwnerMap, map))
                    entries[index++] = entry;
            }
        }

        // 不清空主线程投递队列：其他地图的结果仍需正常执行，
        // 被取消请求的回调会因令牌已取消在队列排空时自行丢弃。
        CancelEntries(entries, reason);
    }

    private static void CancelEntries(RequestEntry[] entries, string reason)
    {
        for (int i = 0; i < entries.Length; i++)
        {
            // 使用 CancelAsync 而非 Cancel：取消回调在 ThreadPool 执行，
            // 避免 HttpClient 等同步取消回调占用主线程造成帧卡顿。
            _ = CancelEntryAsync(entries[i]);
        }

        if (entries.Length > 0)
        {
            Log.Message($"[OARO] 已取消 {entries.Length} 个AI请求，原因：{reason}");
        }
    }

    private static async Task CancelEntryAsync(RequestEntry entry)
    {
        try
        {
            await entry.Cts.CancelAsync().ConfigureAwait(false);
        }
        catch (ObjectDisposedException)
        {
            // 请求已自行结束，CTS 已释放。
        }
        catch (Exception ex)
        {
            Log.Warning($"[OARO] 取消AI请求“{entry.RequestName}”时发生异常：{ex.Message}");
        }
    }

    /// <summary>
    /// 将回调投递到 RimWorld 主线程，在下一帧游戏更新时执行。
    /// 禁止在 IO 线程直接调用游戏状态、Def、Thing 或 UI 相关逻辑。
    /// </summary>
    /// <param name="action">待执行回调。</param>
    public static void PostToMainThread(Action action)
    {
        if (action is null)
            return;
        mainThreadActions.Enqueue(action);
    }

    /// <summary>
    /// 在主线程清空投递队列。由 <see cref="GameComponent_RatkinOrder.GameComponentUpdate"/> 每帧调用。
    /// </summary>
    public static void DrainMainThreadActions()
    {
        int count = mainThreadActions.Count;
        for (int i = 0; i < count; i++)
        {
            if (!mainThreadActions.TryDequeue(out Action action))
                break;
            try
            {
                action();
            }
            catch (OperationCanceledException)
            {
                // 正常取消，静默处理。
            }
            catch (Exception ex)
            {
                ModUtility.LogExceptionError(ex,
                    errorDesc: "执行AI请求主线程回调",
                    typeName: nameof(AIRequestManager),
                    methodName: nameof(DrainMainThreadActions),
                    needStackTrace: true);
            }
        }
    }
}
