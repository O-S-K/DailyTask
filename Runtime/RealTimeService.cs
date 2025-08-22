using System;
using System.Net;
using UnityEngine;

public static class RealTimeService
{
    // Get current time from server every 30 seconds
    private const string TIME_API = "http://worldtimeapi.org/api/ip";

    private static DateTime? cachedServerTime;
    private static DateTime lastFetchLocalTime;
    private const int CACHE_DURATION_SECONDS = 30;
    
    public static DateTime Now(bool useServer)
    {
        if (!useServer)
            return DateTime.Now;
 
        if (cachedServerTime.HasValue && (DateTime.Now - lastFetchLocalTime).TotalSeconds < CACHE_DURATION_SECONDS)
            return cachedServerTime.Value + (DateTime.Now - lastFetchLocalTime);
        try
        {
            using (var client = new WebClient())
            {
                string json = client.DownloadString(TIME_API);

                // Parse JSON thủ công, nhanh gọn
                int index = json.IndexOf("\"datetime\"");
                if (index >= 0)
                {
                    int start = json.IndexOf(":", index) + 2;
                    int end = json.IndexOf("\"", start);
                    string dateTimeStr = json.Substring(start, end - start);
                    if (DateTime.TryParse(dateTimeStr, out DateTime serverTime))
                    {
                        cachedServerTime = serverTime;
                        lastFetchLocalTime = DateTime.Now;
                        return serverTime;
                    }
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[RealTimeService] Cannot fetch server time, fallback to local: {e.Message}");
        }

        // Nếu bị lỗi → fallback về local time
        return DateTime.Now;
    }
}