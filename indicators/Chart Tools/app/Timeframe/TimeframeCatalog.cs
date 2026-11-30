using System.Collections.Generic;
using System.Linq;
using cAlgo.API;

namespace cAlgo.Ct.Timeframe
{
    public class TimeframeCatalog
    {
        public List<TimeFrame> AvailableTimeframes { get; private set; }
        public List<TimeFrame> AvailableRangeTimeframes { get; private set; }
        public List<TimeFrame> AvailableTickTimeframes { get; private set; }
        public List<TimeFrame> AvailableRenkoTimeframes { get; private set; }
        public List<TimeFrame> AvailableHeikinAshiTimeframes { get; private set; }
        public bool ShowStandard { get; set; }
        public bool ShowTick { get; set; }
        public bool ShowRenko { get; set; }
        public bool ShowRange { get; set; }
        public bool ShowHeikinAshi { get; set; }

        public int EnabledTypeCount =>
            (ShowStandard ? 1 : 0) + (ShowTick ? 1 : 0) +
            (ShowRenko ? 1 : 0) + (ShowRange ? 1 : 0) + (ShowHeikinAshi ? 1 : 0);

        public TimeframeCatalog(bool showStandard = true, bool showTick = false, bool showRenko = false, bool showRange = false, bool showHeikinAshi = false)
        {
            ShowStandard = showStandard;
            ShowTick = showTick;
            ShowRenko = showRenko;
            ShowRange = showRange;
            ShowHeikinAshi = showHeikinAshi;

            // Initialize with all available time-based timeframes
            AvailableTimeframes = new List<TimeFrame>
            {
                TimeFrame.Minute,    // M1
                TimeFrame.Minute2,   // M2
                TimeFrame.Minute3,   // M3
                TimeFrame.Minute4,   // M4
                TimeFrame.Minute5,   // M5
                TimeFrame.Minute6,   // M6
                TimeFrame.Minute7,   // M7
                TimeFrame.Minute8,   // M8
                TimeFrame.Minute9,   // M9
                TimeFrame.Minute10,  // M10
                TimeFrame.Minute15,  // M15
                TimeFrame.Minute20,  // M20
                TimeFrame.Minute30,  // M30
                TimeFrame.Minute45,  // M45
                TimeFrame.Hour,      // H1
                TimeFrame.Hour2,     // H2
                TimeFrame.Hour3,     // H3
                TimeFrame.Hour4,     // H4
                TimeFrame.Hour6,     // H6
                TimeFrame.Hour8,     // H8
                TimeFrame.Hour12,    // H12
                TimeFrame.Daily,     // D1
                TimeFrame.Day2,      // D2
                TimeFrame.Day3,      // D3
                TimeFrame.Weekly,    // W1
                TimeFrame.Monthly    // MN
            };

            // Initialize with all available renko-based timeframes
            AvailableRenkoTimeframes = new List<TimeFrame>
            {
                TimeFrame.Renko1,
                TimeFrame.Renko2,
                TimeFrame.Renko3,
                TimeFrame.Renko4,
                TimeFrame.Renko5,
                TimeFrame.Renko6,
                TimeFrame.Renko7,
                TimeFrame.Renko8,
                TimeFrame.Renko9,
                TimeFrame.Renko10,
                TimeFrame.Renko15,
                TimeFrame.Renko20,
                TimeFrame.Renko25,
                TimeFrame.Renko30,
                TimeFrame.Renko35,
                TimeFrame.Renko40,
                TimeFrame.Renko45,
                TimeFrame.Renko50,
                TimeFrame.Renko100,
                TimeFrame.Renko150,
                TimeFrame.Renko200,
                TimeFrame.Renko300,
                TimeFrame.Renko500,
                TimeFrame.Renko800,
                TimeFrame.Renko1000,
                TimeFrame.Renko2000
            };

            // Initialize with all available range-based timeframes
            AvailableRangeTimeframes = new List<TimeFrame>
            {
                TimeFrame.Range1,
                TimeFrame.Range2,
                TimeFrame.Range3,
                TimeFrame.Range4,
                TimeFrame.Range5,
                TimeFrame.Range8,
                TimeFrame.Range10,
                TimeFrame.Range20,
                TimeFrame.Range30,
                TimeFrame.Range50,
                TimeFrame.Range80,
                TimeFrame.Range100,
                TimeFrame.Range150,
                TimeFrame.Range200,
                TimeFrame.Range300,
                TimeFrame.Range500,
                TimeFrame.Range800,
                TimeFrame.Range1000,
                TimeFrame.Range2000,
                TimeFrame.Range5000,
                TimeFrame.Range7500,
                TimeFrame.Range10000
            };

            // Initialize with all available tick-based timeframes
            AvailableTickTimeframes = new List<TimeFrame>
            {
                TimeFrame.Tick,
                TimeFrame.Tick2,
                TimeFrame.Tick3,
                TimeFrame.Tick4,
                TimeFrame.Tick5,
                TimeFrame.Tick6,
                TimeFrame.Tick7,
                TimeFrame.Tick8,
                TimeFrame.Tick9,
                TimeFrame.Tick10,
                TimeFrame.Tick15,
                TimeFrame.Tick20,
                TimeFrame.Tick25,
                TimeFrame.Tick30,
                TimeFrame.Tick40,
                TimeFrame.Tick50,
                TimeFrame.Tick60,
                TimeFrame.Tick80,
                TimeFrame.Tick90,
                TimeFrame.Tick100,
                TimeFrame.Tick150,
                TimeFrame.Tick200,
                TimeFrame.Tick250,
                TimeFrame.Tick300,
                TimeFrame.Tick500,
                TimeFrame.Tick750,
                TimeFrame.Tick1000
            };

            // Initialize with all available Heikin Ashi timeframes
            AvailableHeikinAshiTimeframes = new List<TimeFrame>
            {
                TimeFrame.HeikinMinute,
                TimeFrame.HeikinMinute2,
                TimeFrame.HeikinMinute3,
                TimeFrame.HeikinMinute4,
                TimeFrame.HeikinMinute5,
                TimeFrame.HeikinMinute6,
                TimeFrame.HeikinMinute7,
                TimeFrame.HeikinMinute8,
                TimeFrame.HeikinMinute9,
                TimeFrame.HeikinMinute10,
                TimeFrame.HeikinMinute15,
                TimeFrame.HeikinMinute20,
                TimeFrame.HeikinMinute30,
                TimeFrame.HeikinMinute45,
                TimeFrame.HeikinHour,
                TimeFrame.HeikinHour2,
                TimeFrame.HeikinHour3,
                TimeFrame.HeikinHour4,
                TimeFrame.HeikinHour6,
                TimeFrame.HeikinHour8,
                TimeFrame.HeikinHour12,
                TimeFrame.HeikinDaily,
                TimeFrame.HeikinDay2,
                TimeFrame.HeikinDay3,
                TimeFrame.HeikinWeekly,
                TimeFrame.HeikinMonthly
            };
        }

        public IEnumerable<TimeFrame> GetMinuteTimeframes()
        {
            return AvailableTimeframes.Where(tf =>
                tf == TimeFrame.Minute ||
                tf == TimeFrame.Minute2 ||
                tf == TimeFrame.Minute3 ||
                tf == TimeFrame.Minute4 ||
                tf == TimeFrame.Minute5 ||
                tf == TimeFrame.Minute6 ||
                tf == TimeFrame.Minute7 ||
                tf == TimeFrame.Minute8 ||
                tf == TimeFrame.Minute9 ||
                tf == TimeFrame.Minute10 ||
                tf == TimeFrame.Minute15 ||
                tf == TimeFrame.Minute20 ||
                tf == TimeFrame.Minute30 ||
                tf == TimeFrame.Minute45);
        }

        public IEnumerable<TimeFrame> GetHourTimeframes()
        {
            return AvailableTimeframes.Where(tf =>
                tf == TimeFrame.Hour ||
                tf == TimeFrame.Hour2 ||
                tf == TimeFrame.Hour3 ||
                tf == TimeFrame.Hour4 ||
                tf == TimeFrame.Hour6 ||
                tf == TimeFrame.Hour8 ||
                tf == TimeFrame.Hour12);
        }

        public IEnumerable<TimeFrame> GetDayTimeframes()
        {
            return AvailableTimeframes.Where(tf =>
                tf == TimeFrame.Daily ||
                tf == TimeFrame.Day2 ||
                tf == TimeFrame.Day3);
        }

        public IEnumerable<TimeFrame> GetWeekTimeframes()
        {
            return AvailableTimeframes.Where(tf => tf == TimeFrame.Weekly);
        }

        public IEnumerable<TimeFrame> GetMonthTimeframes()
        {
            return AvailableTimeframes.Where(tf => tf == TimeFrame.Monthly);
        }

        // Methods for range timeframes
        public IEnumerable<TimeFrame> GetRangeTimeframesFirstLine()
        {
            return AvailableRangeTimeframes.Where(tf =>
                tf == TimeFrame.Range1 ||
                tf == TimeFrame.Range2 ||
                tf == TimeFrame.Range3 ||
                tf == TimeFrame.Range4 ||
                tf == TimeFrame.Range5 ||
                tf == TimeFrame.Range8 ||
                tf == TimeFrame.Range10 ||
                tf == TimeFrame.Range20 ||
                tf == TimeFrame.Range30 ||
                tf == TimeFrame.Range50 ||
                tf == TimeFrame.Range80);
        }

        public IEnumerable<TimeFrame> GetRangeTimeframesSecondLine()
        {
            return AvailableRangeTimeframes.Where(tf =>
                tf == TimeFrame.Range100 ||
                tf == TimeFrame.Range150 ||
                tf == TimeFrame.Range200 ||
                tf == TimeFrame.Range300 ||
                tf == TimeFrame.Range500 ||
                tf == TimeFrame.Range800 ||
                tf == TimeFrame.Range1000 ||
                tf == TimeFrame.Range2000 ||
                tf == TimeFrame.Range5000 ||
                tf == TimeFrame.Range7500 ||
                tf == TimeFrame.Range10000);
        }

        // Methods for tick timeframes
        public IEnumerable<TimeFrame> GetTickTimeframesFirstLine()
        {
            return AvailableTickTimeframes.Where(tf =>
                tf == TimeFrame.Tick ||
                tf == TimeFrame.Tick2 ||
                tf == TimeFrame.Tick3 ||
                tf == TimeFrame.Tick4 ||
                tf == TimeFrame.Tick5 ||
                tf == TimeFrame.Tick6 ||
                tf == TimeFrame.Tick7 ||
                tf == TimeFrame.Tick8 ||
                tf == TimeFrame.Tick9 ||
                tf == TimeFrame.Tick10 ||
                tf == TimeFrame.Tick15 ||
                tf == TimeFrame.Tick20 ||
                tf == TimeFrame.Tick25 ||
                tf == TimeFrame.Tick30 ||
                tf == TimeFrame.Tick40 ||
                tf == TimeFrame.Tick50);
        }

        public IEnumerable<TimeFrame> GetTickTimeframesSecondLine()
        {
            return AvailableTickTimeframes.Where(tf =>
                tf == TimeFrame.Tick60 ||
                tf == TimeFrame.Tick80 ||
                tf == TimeFrame.Tick90 ||
                tf == TimeFrame.Tick100 ||
                tf == TimeFrame.Tick150 ||
                tf == TimeFrame.Tick200 ||
                tf == TimeFrame.Tick250 ||
                tf == TimeFrame.Tick300 ||
                tf == TimeFrame.Tick500 ||
                tf == TimeFrame.Tick750 ||
                tf == TimeFrame.Tick1000);
        }

        // Methods for Heikin Ashi timeframes
        public IEnumerable<TimeFrame> GetHeikinAshiMinuteTimeframes()
        {
            return AvailableHeikinAshiTimeframes.Where(tf =>
                tf == TimeFrame.HeikinMinute ||
                tf == TimeFrame.HeikinMinute2 ||
                tf == TimeFrame.HeikinMinute3 ||
                tf == TimeFrame.HeikinMinute4 ||
                tf == TimeFrame.HeikinMinute5 ||
                tf == TimeFrame.HeikinMinute6 ||
                tf == TimeFrame.HeikinMinute7 ||
                tf == TimeFrame.HeikinMinute8 ||
                tf == TimeFrame.HeikinMinute9 ||
                tf == TimeFrame.HeikinMinute10 ||
                tf == TimeFrame.HeikinMinute15 ||
                tf == TimeFrame.HeikinMinute20 ||
                tf == TimeFrame.HeikinMinute30 ||
                tf == TimeFrame.HeikinMinute45);
        }

        public IEnumerable<TimeFrame> GetHeikinAshiHourTimeframes()
        {
            return AvailableHeikinAshiTimeframes.Where(tf =>
                tf == TimeFrame.HeikinHour ||
                tf == TimeFrame.HeikinHour2 ||
                tf == TimeFrame.HeikinHour3 ||
                tf == TimeFrame.HeikinHour4 ||
                tf == TimeFrame.HeikinHour6 ||
                tf == TimeFrame.HeikinHour8 ||
                tf == TimeFrame.HeikinHour12);
        }

        public IEnumerable<TimeFrame> GetHeikinAshiDayTimeframes()
        {
            return AvailableHeikinAshiTimeframes.Where(tf =>
                tf == TimeFrame.HeikinDaily ||
                tf == TimeFrame.HeikinDay2 ||
                tf == TimeFrame.HeikinDay3);
        }

        public IEnumerable<TimeFrame> GetHeikinAshiWeekTimeframes()
        {
            return AvailableHeikinAshiTimeframes.Where(tf => tf == TimeFrame.HeikinWeekly);
        }

        public IEnumerable<TimeFrame> GetHeikinAshiMonthTimeframes()
        {
            return AvailableHeikinAshiTimeframes.Where(tf => tf == TimeFrame.HeikinMonthly);
        }

        public Dictionary<string, List<TimeFrame>> GetTimeframeGroups()
        {
            var result = new Dictionary<string, List<TimeFrame>>();

            if (ShowStandard)
            {
                result["Minutes"] = GetMinuteTimeframes().ToList();
                result["Hours"] = GetHourTimeframes().ToList();
                result["Days"] = GetDayTimeframes().ToList();
                result["Weeks"] = GetWeekTimeframes().ToList();
                result["Months"] = GetMonthTimeframes().ToList();
            }
            if (ShowTick)
            {
                result["Tick-Tick50"] = GetTickTimeframesFirstLine().ToList();
                result["Tick60-Tick1000"] = GetTickTimeframesSecondLine().ToList();
            }
            if (ShowRenko)
            {
                result["Renko"] = AvailableRenkoTimeframes;
            }
            if (ShowRange)
            {
                result["Range 1-80"] = GetRangeTimeframesFirstLine().ToList();
                result["Range 100-10000"] = GetRangeTimeframesSecondLine().ToList();
            }
            if (ShowHeikinAshi)
            {
                result["HeikinMinutes"] = GetHeikinAshiMinuteTimeframes().ToList();
                result["HeikinHours"] = GetHeikinAshiHourTimeframes().ToList();
                result["HeikinDays"] = GetHeikinAshiDayTimeframes().ToList();
                result["HeikinWeeks"] = GetHeikinAshiWeekTimeframes().ToList();
                result["HeikinMonths"] = GetHeikinAshiMonthTimeframes().ToList();
            }

            return result;
        }

        public string GetButtonText(TimeFrame timeFrame)
        {
            return timeFrame.ToShortString();
        }
    }
}
