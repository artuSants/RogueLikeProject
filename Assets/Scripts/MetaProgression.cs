using UnityEngine;

/// <summary>
/// Meta-progressão persistente do jogo (estatísticas entre runs), salva com
/// PlayerPrefs: kills totais, runs jogadas, melhor tempo e maior nível.
///
/// Não guarda nenhum bônus de gameplay por enquanto — é a base de dados
/// para futuras recompensas permanentes. O salvamento em disco (Save)
/// acontece no fim da run, para não escrever a cada kill.
/// </summary>
public static class MetaProgression
{
    private const string KeyTotalKills = "meta_totalKills";
    private const string KeyTotalRuns = "meta_totalRuns";
    private const string KeyBestTime = "meta_bestTimeSeconds";
    private const string KeyBestLevel = "meta_bestLevel";

    private static bool loaded = false;

    public static int TotalKills { get; private set; }
    public static int TotalRuns { get; private set; }
    public static float BestTimeSeconds { get; private set; }
    public static int BestLevel { get; private set; }

    /// <summary>Kills da run atual (zera a cada RecordRun).</summary>
    public static int CurrentRunKills { get; private set; }

    /// <summary>Kills da última run encerrada (para a tela de Game Over).</summary>
    public static int LastRunKills { get; private set; }

    private static void EnsureLoaded()
    {
        if (loaded) return;
        loaded = true;

        TotalKills = PlayerPrefs.GetInt(KeyTotalKills, 0);
        TotalRuns = PlayerPrefs.GetInt(KeyTotalRuns, 0);
        BestTimeSeconds = PlayerPrefs.GetFloat(KeyBestTime, 0f);
        BestLevel = PlayerPrefs.GetInt(KeyBestLevel, 0);
    }

    /// <summary>Chamado a cada morte de inimigo (EnemyHealth).</summary>
    public static void RecordKill()
    {
        EnsureLoaded();
        CurrentRunKills++;
        TotalKills++;
    }

    /// <summary>Chamado no Game Over: fecha a run, atualiza recordes e salva.</summary>
    public static void RecordRun(float timeSeconds, int level)
    {
        EnsureLoaded();

        TotalRuns++;
        if (timeSeconds > BestTimeSeconds) BestTimeSeconds = timeSeconds;
        if (level > BestLevel) BestLevel = level;

        PlayerPrefs.SetInt(KeyTotalKills, TotalKills);
        PlayerPrefs.SetInt(KeyTotalRuns, TotalRuns);
        PlayerPrefs.SetFloat(KeyBestTime, BestTimeSeconds);
        PlayerPrefs.SetInt(KeyBestLevel, BestLevel);
        PlayerPrefs.Save();

        LastRunKills = CurrentRunKills;
        CurrentRunKills = 0;
    }

    /// <summary>Resumo formatado para a tela de Game Over.</summary>
    public static string GetSummaryText()
    {
        EnsureLoaded();

        int bestMin = Mathf.FloorToInt(BestTimeSeconds / 60f);
        int bestSec = Mathf.FloorToInt(BestTimeSeconds % 60f);

        return $"Kills nesta run: {LastRunKills}\n" +
               $"Recorde de tempo: {bestMin:00}:{bestSec:00}  |  Maior nível: {BestLevel}\n" +
               $"Total: {TotalKills} kills em {TotalRuns} runs";
    }

    /// <summary>Apaga todas as estatísticas salvas (uso futuro em opções/reset).</summary>
    public static void ResetAll()
    {
        EnsureLoaded();
        TotalKills = 0;
        TotalRuns = 0;
        BestTimeSeconds = 0f;
        BestLevel = 0;
        CurrentRunKills = 0;

        PlayerPrefs.DeleteKey(KeyTotalKills);
        PlayerPrefs.DeleteKey(KeyTotalRuns);
        PlayerPrefs.DeleteKey(KeyBestTime);
        PlayerPrefs.DeleteKey(KeyBestLevel);
        PlayerPrefs.Save();
    }
}
