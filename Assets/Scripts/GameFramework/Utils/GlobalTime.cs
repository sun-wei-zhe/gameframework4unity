// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: SunWeiZhe
// @Maintainer: SunWeiZhe
// @Description: 游戏权威时间查询
// @Date: 2024-12-4
// ==================================================

using System;

public class GlobalTime
{
    public static long Time => _serverTime + _offsetTime;
    public static long RawTime => _serverTime;

    private static long _serverTime;
    private static long _localTime;
    private static long _offsetTime;

    #region Public Methods

    /// <summary>
    /// 设置服务器时间
    /// </summary>
    /// <param name="time">ms</param>
    public static void SetServerTime(long time)
    {
        _serverTime = time;
    }

    public static long GetServerTime()
    {
        return _serverTime;
    }

    public static long GetLocalTime()
    {
        return DateTime.Now.ConvertToTimestamp();
    }

    /// <summary>
    /// 两个时间间的天数差值
    /// </summary>
    /// <param name="lasttime">前一天</param>
    /// <param name="now">后一天</param>
    /// <param name="offsetSeconds">刷新时间秒数，例如6点刷新，则为6*3600</param>
    /// <returns></returns>
    public static int GetDayDiff(DateTime lasttime, DateTime now, int offsetSeconds = 0)
    {
        var d1 = lasttime - new TimeSpan(0, 0, offsetSeconds);
        var d2 = now - new TimeSpan(0, 0, offsetSeconds);
        d1 = new DateTime(d1.Year, d1.Month, d1.Day);
        d2 = new DateTime(d2.Year, d2.Month, d2.Day);
        return (int)d2.Subtract(d1).TotalDays;
    }

    /// <summary>
    /// 两个时间间的周数差值
    /// </summary>
    /// <param name="lasttime"></param>
    /// <param name="now"></param>
    /// <param name="startDay"></param>
    /// <param name="offsetSeconds"></param>
    /// <returns></returns>
    public static int GetWeekDiff(DateTime lasttime, DateTime now, DayOfWeek startDay = DayOfWeek.Monday, int offsetSeconds = 0)
    {
        var d1 = lasttime.Subtract(new TimeSpan(0, 0, offsetSeconds)).Date;
        var d2 = now.Subtract(new TimeSpan(0, 0, offsetSeconds)).Date;
        d1 = SetDayToDayOfWeek(d1, startDay);
        d2 = SetDayToDayOfWeek(d2, startDay);
        return (int)((d2 - d1).TotalDays / 7);
    }

    /// <summary>
    /// 两个时间间的月数差值
    /// </summary>
    /// <param name="lasttime"></param>
    /// <param name="now"></param>
    /// <param name="offsetSeconds"></param>
    /// <returns></returns>
    public static int GetMonthDiff(DateTime lasttime, DateTime now, int offsetSeconds = 0)
    {
        var d1 = lasttime.Subtract(new TimeSpan(0, 0, offsetSeconds)).Date;
        var d2 = now.Subtract(new TimeSpan(0, 0, offsetSeconds)).Date;
        d1 = new DateTime(d1.Year, d1.Month, 1);
        d2 = new DateTime(d2.Year, d2.Month, 1);
        int diff = 12 * (d2.Year - d1.Year) + d2.Month - d1.Month;
        return diff;
    }

    #endregion

    #region Private Methods

    private static DateTime SetDayToDayOfWeek(DateTime date, DayOfWeek dayOfWeek)
    {
        int day1 = dayOfWeek == DayOfWeek.Sunday ? 7 : (int)dayOfWeek;
        int day2 = date.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)date.DayOfWeek;
        int dayOffset = day1 - day2;
        if (dayOffset > 0) dayOffset -= 7;
        return date.AddDays(dayOffset);
    }

    #endregion
}

public static class TimeExtensions
{
    public static DateTime ConvertToDateTime(this long timestamp)
    {
        return new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(timestamp);
    }

    public static long ConvertToTimestamp(this DateTime dateTime)
    {
        return (long)(dateTime - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;
    }
}