using NightOcean.SimpleAIClient;
using OberoniaAurea.RatkinOrder.DataLibrary;
using OberoniaAurea.RatkinOrder.Utility;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Verse;

namespace OberoniaAurea.RatkinOrder;

public static class AIInteractionUtility
{
    /// <summary>
    /// 使用 AI 替换善行求助任务的对话文本，结果在主线程应用，请求失效时直接丢弃。
    /// </summary>
    public static async Task ReplaceMercyQuestTalkText(Quest quest, MercyQuestDef mercyQuestDef, CancellationToken cancellationToken)
    {
        if (quest is null || mercyQuestDef is null)
            return;
        AIInteractionHandler handler = AIInteractionHandler.Instance;
        if (handler is null)
            return;

        QuestPart_LordJob_HelpSeeker helpSeekerPart = quest.PartsListForReading.OfType<QuestPart_LordJob_HelpSeeker>().FirstOrFallback(fallback: null);
        if (helpSeekerPart is null)
            return;

        List<ClientMessage> mercyQuestTalkPrompts = DecoratePromptUtility.GetMercyQuestTalkPrompt(mercyQuestDef).ToList();
        if (mercyQuestTalkPrompts.NullOrEmpty())
            return;

        ServerResponse serverResponse = await handler.TryGetStreamChatCompletionsAsync(mercyQuestTalkPrompts, cancellationToken).ConfigureAwait(false);
        PostResultToMainThread(handler, serverResponse, cancellationToken, delegate
        {
            QuestState? questState = helpSeekerPart.quest?.State;
            if (questState == QuestState.Ongoing || questState == QuestState.NotYetAccepted)
            {
                Log.Message("[OARO] 已使用AI生成善行求助对话");
                helpSeekerPart.SetRawTalkText(serverResponse.Content);
            }
        });
    }

    /// <summary>
    /// 使用 AI 生成友好分部对事件的慰问信，结果在主线程应用，请求失效时直接丢弃。
    /// </summary>
    public static async Task SendIncidentConcernLetter(Branch branch, IncidentDef incidentDef, IncidentParms parms, CancellationToken cancellationToken)
    {
        if (!branch.IsValid() || incidentDef is null || parms is null)
            return;
        AIInteractionHandler handler = AIInteractionHandler.Instance;
        if (handler is null)
            return;

        int delayDays = Rand.Range(1, 3);
        List<ClientMessage> incidentConcernPrompts = DecoratePromptUtility.GetIncidentConcernPrompt(branch, incidentDef, parms, delayDays).ToList();
        if (incidentConcernPrompts.NullOrEmpty())
            return;

        ServerResponse serverResponse = await handler.TryGetStreamChatCompletionsAsync(incidentConcernPrompts, cancellationToken).ConfigureAwait(false);
        PostResultToMainThread(handler, serverResponse, cancellationToken, delegate
        {
            if (!branch.IsValid())
                return;

            Log.Message("[OARO] 已使用AI生成来自友好分部的慰问");
            OrderLetterUtility.ReceiveLetter(
                label: "OARO_LetterLabel_IncidentConcern".Translate(branch.Name.Named(OARO_KeyLibrary_FormatArgName.BranchName)),
                text: serverResponse.Content,
                def: OrderLetterDefOf.OARO_OfficialLetter,
                relatedOrder: branch.RatkinOrder,
                relatedBranch: branch,
                sender: branch.Name,
                delayDays: delayDays,
                relatedLetterType: OrderLetter.RelatedLetterType.Positive
                );
        });
    }

    /// <summary>
    /// 使用 AI 生成随机分部对善行任务的赞赏信，结果在主线程应用，请求失效时直接丢弃。
    /// </summary>
    public static async Task SendMercyQuestAdmireLetter(Branch branch, Quest quest, MercyQuestDef mercyQuestDef, CancellationToken cancellationToken)
    {
        if (branch is null || quest is null || mercyQuestDef is null)
            return;
        AIInteractionHandler handler = AIInteractionHandler.Instance;
        if (handler is null)
            return;

        int delayDays = Rand.Range(1, 5);
        List<ClientMessage> mercyQuestAdmirePrompts = DecoratePromptUtility.GetMercyQuestAdmirePrompt(branch, quest, mercyQuestDef, delayDays).ToList();
        if (mercyQuestAdmirePrompts.NullOrEmpty())
            return;

        ServerResponse serverResponse = await handler.TryGetStreamChatCompletionsAsync(mercyQuestAdmirePrompts, cancellationToken).ConfigureAwait(false);
        PostResultToMainThread(handler, serverResponse, cancellationToken, delegate
        {
            if (!branch.IsValid())
                return;

            Log.Message("[OARO] 已使用AI生成来自随机分部的善行赞赏");
            OrderLetter_SimpleAttachments orderLetter = (OrderLetter_SimpleAttachments)OrderLetterUtility.MakeOrderLetter(
                label: "OARO_LetterLabel_MercyQuestAdmire".Translate(branch.Name.Named(OARO_KeyLibrary_FormatArgName.BranchName)),
                text: serverResponse.Content,
                def: OrderLetterDefOf.OARO_OfficialLetter_SimpleAttachments,
                relatedOrder: branch.RatkinOrder,
                relatedBranch: branch,
                sender: branch.NameColored,
                relatedLetterType: OrderLetter.RelatedLetterType.Positive);
            OrderRecommendation orderRecommendation = RecommendationUtility.MakeRecommendationForPlayer(count: 1);
            orderLetter.AddAttachment(orderRecommendation);
            OrderLetterBox.Instance.ReceiveLetter(orderLetter, delayDays: delayDays);
        });
    }

    /// <summary>
    /// 将 AI 结果投递回主线程；已取消、游戏已切换或结果不可用时直接丢弃。
    /// </summary>
    private static void PostResultToMainThread(AIInteractionHandler handler, ServerResponse serverResponse, CancellationToken cancellationToken, Action applyResult)
    {
        AIRequestManager.PostToMainThread(delegate
        {
            if (cancellationToken.IsCancellationRequested)
                return;
            if (!handler.CurGameValid)
                return;

            handler.RecordTokenUsage(serverResponse);
            if (!serverResponse.IsUsable)
                return;

            applyResult();
        });
    }
}
