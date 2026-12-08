using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class HighScoreData
{
    public List<HighScoreEntry> entries = new List<HighScoreEntry>();
}

public static class HighScoreStore
{
    private const int MaximumEntries = 10;
    private static readonly string FileName = "rexyscores.json";

    public static string FilePath
    {
        get { return Path.Combine(Application.persistentDataPath, FileName); }
    }

    public static List<HighScoreEntry> Load()
    {
        try
        {
            if (!File.Exists(FilePath))
                return new List<HighScoreEntry>();

            string json = File.ReadAllText(FilePath);
            HighScoreData data = JsonUtility.FromJson<HighScoreData>(json);

            if (data == null || data.entries == null)
                return new List<HighScoreEntry>();

            data.entries.Sort(CompareEntries);
            if (data.entries.Count > MaximumEntries)
                data.entries.RemoveRange(MaximumEntries, data.entries.Count - MaximumEntries);
            return data.entries;
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            return new List<HighScoreEntry>();
        }
    }

    public static bool EntersTopTen(int score)
    {
        List<HighScoreEntry> entries = Load();
        if (entries.Count < MaximumEntries)
            return score > 0;

        return score > entries[entries.Count - 1].score;
    }

    public static int MaximumScore()
    {
        List<HighScoreEntry> entries = Load();
        if (entries.Count == 0)
            return 0;

        return entries[0].score;
    }

    public static bool AddEntry(string name, int level, int score)
    {
        List<HighScoreEntry> entries = Load();

        HighScoreEntry entry = new HighScoreEntry
        {
            name = string.IsNullOrWhiteSpace(name) ? "ANÓNIMO" : name.Trim(),
            level = Mathf.Max(1, level),
            score = Mathf.Max(0, score)
        };

        entries.Add(entry);
        entries.Sort(CompareEntries);

        if (entries.Count > MaximumEntries)
            entries.RemoveRange(MaximumEntries, entries.Count - MaximumEntries);

        HighScoreData data = new HighScoreData { entries = entries };

        try
        {
            Directory.CreateDirectory(Application.persistentDataPath);
            File.WriteAllText(FilePath, JsonUtility.ToJson(data, true));
            return true;
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            return false;
        }
    }

    private static int CompareEntries(HighScoreEntry left, HighScoreEntry right)
    {
        int scoreComparison = right.score.CompareTo(left.score);
        if (scoreComparison != 0)
            return scoreComparison;

        int levelComparison = right.level.CompareTo(left.level);
        if (levelComparison != 0)
            return levelComparison;

        return string.Compare(left.name, right.name, StringComparison.OrdinalIgnoreCase);
    }
}
