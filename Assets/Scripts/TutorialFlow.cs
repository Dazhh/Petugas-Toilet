using UnityEngine;

public static class TutorialFlow
{
    public static bool IsTutorialActive =>
        Day2IntroController.Instance != null
            ? Day2IntroController.Instance.IsTutorialActive
            : (Day1IntroController.Instance != null && Day1IntroController.Instance.IsTutorialActive);

    public static int CurrentTutorialStep =>
        Day2IntroController.Instance != null
            ? Day2IntroController.Instance.CurrentTutorialStep
            : (Day1IntroController.Instance != null ? Day1IntroController.Instance.CurrentTutorialStep : 0);

    public static bool IsTrialAfterStep8 =>
        Day2IntroController.Instance != null
            ? Day2IntroController.Instance.IsTrialAfterStep8
            : (Day1IntroController.Instance != null && Day1IntroController.Instance.IsTrialAfterStep8);

    public static bool CanDragNPC =>
        Day2IntroController.Instance != null
            ? Day2IntroController.Instance.CanDragNPC
            : (Day1IntroController.Instance == null || Day1IntroController.Instance.CanDragNPC);

    public static void ShowPatienceBarTutorial(GameObject npc)
    {
        if (Day2IntroController.Instance != null)
            Day2IntroController.Instance.ShowPatienceBarTutorial(npc);
        else if (Day1IntroController.Instance != null)
            Day1IntroController.Instance.ShowPatienceBarTutorial(npc);
    }

    public static void TriggerToiletTimerTutorial(GameObject bar)
    {
        if (Day2IntroController.Instance != null)
            Day2IntroController.Instance.TriggerToiletTimerTutorial(bar);
        else if (Day1IntroController.Instance != null)
            Day1IntroController.Instance.TriggerToiletTimerTutorial(bar);
    }

    public static void TriggerCoinTutorial(GameObject npc)
    {
        if (Day2IntroController.Instance != null)
            Day2IntroController.Instance.TriggerCoinTutorial(npc);
        else if (Day1IntroController.Instance != null)
            Day1IntroController.Instance.TriggerCoinTutorial(npc);
    }

    public static void OnCoinCollectedInTutorial()
    {
        if (Day2IntroController.Instance != null)
            Day2IntroController.Instance.OnCoinCollectedInTutorial();
        else if (Day1IntroController.Instance != null)
            Day1IntroController.Instance.OnCoinCollectedInTutorial();
    }

    public static void TriggerDayProgressTutorialIfReady()
    {
        if (Day2IntroController.Instance != null)
            Day2IntroController.Instance.TriggerDayProgressTutorialIfReady();
        else if (Day1IntroController.Instance != null)
            Day1IntroController.Instance.TriggerDayProgressTutorialIfReady();
    }

    public static void ConsumeTrialStep8()
    {
        if (Day2IntroController.Instance != null)
            Day2IntroController.Instance.ConsumeTrialStep8();
        else if (Day1IntroController.Instance != null)
            Day1IntroController.Instance.ConsumeTrialStep8();
    }

    public static void SetLastUsedToilet(GameObject toilet)
    {
        if (Day2IntroController.Instance != null)
            Day2IntroController.Instance.SetLastUsedToilet(toilet);
        else if (Day1IntroController.Instance != null)
            Day1IntroController.Instance.SetLastUsedToilet(toilet);
    }

    public static void PrepareStep10()
    {
        if (Day2IntroController.Instance != null)
            Day2IntroController.Instance.PrepareStep10();
        else if (Day1IntroController.Instance != null)
            Day1IntroController.Instance.PrepareStep10();
    }

    public static void TriggerStep10TutorialIfReady()
    {
        if (Day2IntroController.Instance != null)
            Day2IntroController.Instance.TriggerStep10TutorialIfReady();
        else if (Day1IntroController.Instance != null)
            Day1IntroController.Instance.TriggerStep10TutorialIfReady();
    }

    public static void OnShopOpeningStartedInTutorial()
    {
        if (Day2IntroController.Instance != null)
            Day2IntroController.Instance.OnShopOpeningStartedInTutorial();
        else if (Day1IntroController.Instance != null)
            Day1IntroController.Instance.OnShopOpeningStartedInTutorial();
    }

    public static void OnShopFullyOpenedInTutorial()
    {
        if (Day2IntroController.Instance != null)
            Day2IntroController.Instance.OnShopFullyOpenedInTutorial();
        else if (Day1IntroController.Instance != null)
            Day1IntroController.Instance.OnShopFullyOpenedInTutorial();
    }

    public static void OnBuyItemInTutorial(bool isPompa)
    {
        if (isPompa)
        {
            if (Day2IntroController.Instance != null)
                Day2IntroController.Instance.OnPompaBoughtInTutorial();
        }
        else
        {
            if (Day1IntroController.Instance != null)
                Day1IntroController.Instance.OnPelBoughtInTutorial();
        }
    }

    public static void OnShopClosingStartedInTutorial()
    {
        if (Day2IntroController.Instance != null)
            Day2IntroController.Instance.OnShopClosingStartedInTutorial();
        else if (Day1IntroController.Instance != null)
            Day1IntroController.Instance.OnShopClosingStartedInTutorial();
    }

    public static void OnShopFullyClosedInTutorial()
    {
        if (Day2IntroController.Instance != null)
            Day2IntroController.Instance.OnShopFullyClosedInTutorial();
        else if (Day1IntroController.Instance != null)
            Day1IntroController.Instance.OnShopFullyClosedInTutorial();
    }

    public static void OnToolHudClickedInTutorial(bool isPompa)
    {
        if (isPompa)
        {
            if (Day2IntroController.Instance != null)
                Day2IntroController.Instance.OnPompaHudClickedInTutorial();
        }
        else
        {
            if (Day1IntroController.Instance != null)
                Day1IntroController.Instance.OnPelHudClickedInTutorial();
        }
    }

    public static void OnToiletCleanedInTutorial()
    {
        if (Day2IntroController.Instance != null)
            Day2IntroController.Instance.OnToiletCleanedInTutorial();
        else if (Day1IntroController.Instance != null)
            Day1IntroController.Instance.OnToiletCleanedInTutorial();
    }
}