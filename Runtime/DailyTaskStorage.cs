using UnityEngine;
using System;

public static class DailyTaskStorage
{
    private const string LAST_LOGIN_KEY = "LAST_LOGIN_DATE";

    public static DateTime? GetLastLoginDate()
    {
        if (PlayerPrefs.HasKey(LAST_LOGIN_KEY))
        {
            string str = PlayerPrefs.GetString(LAST_LOGIN_KEY);
            if (DateTime.TryParseExact(str, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out var date))
                return date;
        }
        return null;
    }

    public static void SetTodayAsLastLogin(DateTime today)
    {
        PlayerPrefs.SetString(LAST_LOGIN_KEY, today.ToString("yyyy-MM-dd"));
        PlayerPrefs.Save();
    }

    public static TimeSpan GetTimeLeftUntilReset(bool useServerTime)
    {
        DateTime now = RealTimeService.Now(useServerTime);
        DateTime nextReset = now.Date.AddDays(1);
        return nextReset - now;
    }
}