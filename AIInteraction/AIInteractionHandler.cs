using NightOcean.SimpleAIClient;
using NightOcean.SimpleAIClient.OpenAI;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Verse;

namespace OberoniaAurea.RatkinOrder;

using static ServerResponse;

internal class AIInteractionHandler
{
    private static HttpClient httpClient;
    public static HttpClient HttpClient => httpClient ??= new HttpClient()
    {
        Timeout = TimeSpan.FromSeconds(90d)
    };

    public static AIInteractionHandler Instance { get; private set; }

    public bool IsBusy { get; private set; }
    private Game HandleGame { get; }

    private Client Client { get; set; }

    public static int GameTotalTokensUsed { get; set; }
    public int TotalTokensUsed { get; set; }

    public bool CurGameValid => Current.Game is not null && Current.Game == HandleGame;

    public AIInteractionHandler()
    {
        Instance = this;
        HandleGame = Current.Game;
    }

    public static void ClearStaticCache()
    {
        AIRequestManager.CancelAll("AI交互处理器被清理");
        Instance = null;
    }

    private Client GetAIClient()
    {
        if (Client is null)
        {
            try
            {
                Client = new Client(
                    endPointURL: RatkinOrderSettings.AIServiceUrl,
                    model: RatkinOrderSettings.AIModelName,
                    apiKey: RatkinOrderSettings.APIKey);
            }
            catch (Exception ex1)
            {
                Log.Error($"[OARO] AI客户端更新失败：{ex1.Message}\n{ex1.StackTrace}");
                Messages.Message("OARO_Message_AIConfigError".Translate(), MessageTypeDefOf.NegativeEvent, historical: false);
                Client = null;
            }
        }
        else
        {
            try
            {
                Client.SetClientConfig(
                    endPointURL: RatkinOrderSettings.AIServiceUrl,
                    model: RatkinOrderSettings.AIModelName,
                    apiKey: RatkinOrderSettings.APIKey
                );
            }
            catch (Exception ex2)
            {
                Log.Error($"[OARO] AI客户端更新失败：{ex2.Message}\n{ex2.StackTrace}");
                Messages.Message("OARO_Message_AIConfigError".Translate(), MessageTypeDefOf.NegativeEvent, historical: false);
                Client = null;
            }
        }

        return Client;
    }

    /// <summary>
    /// 向 AI 服务发起流式对话请求。取消与网络异常均不向外抛出，统一返回不可用的 <see cref="ServerResponse"/>。
    /// 返回结果必须在主线程处理，且处理前需重新检查取消状态。
    /// </summary>
    /// <param name="clientMessages">对话消息集合。</param>
    /// <param name="cancellationToken">请求取消令牌，由 <see cref="AIRequestManager"/> 统一管理。</param>
    public async Task<ServerResponse> TryGetStreamChatCompletionsAsync(IEnumerable<ClientMessage> clientMessages, CancellationToken cancellationToken)
    {
        Client client = GetAIClient();
        if (client is null)
            return Invalid("[OARO] 获取AI客户端失败。");

        try
        {
            ServerResponse serverResponse = await client
                .StreamChatCompletionsAsync(HttpClient, clientMessages, cancellationToken: cancellationToken)
                .ConfigureAwait(continueOnCapturedContext: false);

            if (serverResponse is null)
                return Invalid("[OARO] 服务器回复为null");

            return serverResponse;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // 主动取消属于正常流程，静默处理。
            return new ServerResponse(content: null, totalTokensUsed: -1, ResponseStatus.Abort)
            {
                LastErrorMessage = "[OARO] AI请求已取消。"
            };
        }
        catch (OperationCanceledException ex)
        {
            Log.Warning($"[OARO] AI内容流式生成超时：{ex.Message}");
            return new ServerResponse(content: null, totalTokensUsed: -1, ResponseStatus.Abort)
            {
                LastErrorMessage = ex.Message
            };
        }
        catch (Exception ex)
        {
            Log.Warning($"[OARO] AI内容流式生成失败：{ex.Message}\n{ex.StackTrace}");
            return Invalid(ex.Message);
        }
    }

    /// <summary>
    /// 累计本次响应消耗的 token，仅在主线程调用。
    /// </summary>
    /// <param name="serverResponse">AI 服务返回结果。</param>
    public void RecordTokenUsage(ServerResponse serverResponse)
    {
        if (serverResponse is null || serverResponse.TotalTokensUsed <= 0)
            return;

        GameTotalTokensUsed += serverResponse.TotalTokensUsed;
        TotalTokensUsed += serverResponse.TotalTokensUsed;
    }
}
