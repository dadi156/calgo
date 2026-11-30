using cAlgo.API;

namespace cAlgo.Ct.Timeframe
{
    public static class TimeFrameExtensions
    {
        /// <summary>
        /// Converts TimeFrame to short string representation (e.g., m1, H1, D1, r1, r1k, T1, T1k)
        /// </summary>
        public static string ToShortString(this TimeFrame timeFrame)
        {
            // Time-based timeframes
            if (timeFrame == TimeFrame.Minute)
                return "m1";
            else if (timeFrame == TimeFrame.Minute2)
                return "m2";
            else if (timeFrame == TimeFrame.Minute3)
                return "m3";
            else if (timeFrame == TimeFrame.Minute4)
                return "m4";
            else if (timeFrame == TimeFrame.Minute5)
                return "m5";
            else if (timeFrame == TimeFrame.Minute6)
                return "m6";
            else if (timeFrame == TimeFrame.Minute7)
                return "m7";
            else if (timeFrame == TimeFrame.Minute8)
                return "m8";
            else if (timeFrame == TimeFrame.Minute9)
                return "m9";
            else if (timeFrame == TimeFrame.Minute10)
                return "m10";
            else if (timeFrame == TimeFrame.Minute15)
                return "m15";
            else if (timeFrame == TimeFrame.Minute20)
                return "m20";
            else if (timeFrame == TimeFrame.Minute30)
                return "m30";
            else if (timeFrame == TimeFrame.Minute45)
                return "m45";
            else if (timeFrame == TimeFrame.Hour)
                return "h1";
            else if (timeFrame == TimeFrame.Hour2)
                return "h2";
            else if (timeFrame == TimeFrame.Hour3)
                return "h3";
            else if (timeFrame == TimeFrame.Hour4)
                return "h4";
            else if (timeFrame == TimeFrame.Hour6)
                return "h6";
            else if (timeFrame == TimeFrame.Hour8)
                return "h8";
            else if (timeFrame == TimeFrame.Hour12)
                return "h12";
            else if (timeFrame == TimeFrame.Daily)
                return "D1";
            else if (timeFrame == TimeFrame.Day2)
                return "D2";
            else if (timeFrame == TimeFrame.Day3)
                return "D3";
            else if (timeFrame == TimeFrame.Weekly)
                return "W";
            else if (timeFrame == TimeFrame.Monthly)
                return "MN";

            // Heikin Ashi timeframes
            else if (timeFrame == TimeFrame.HeikinMinute)
                return "Hm1";
            else if (timeFrame == TimeFrame.HeikinMinute2)
                return "Hm2";
            else if (timeFrame == TimeFrame.HeikinMinute3)
                return "Hm3";
            else if (timeFrame == TimeFrame.HeikinMinute4)
                return "Hm4";
            else if (timeFrame == TimeFrame.HeikinMinute5)
                return "Hm5";
            else if (timeFrame == TimeFrame.HeikinMinute6)
                return "Hm6";
            else if (timeFrame == TimeFrame.HeikinMinute7)
                return "Hm7";
            else if (timeFrame == TimeFrame.HeikinMinute8)
                return "Hm8";
            else if (timeFrame == TimeFrame.HeikinMinute9)
                return "Hm9";
            else if (timeFrame == TimeFrame.HeikinMinute10)
                return "Hm10";
            else if (timeFrame == TimeFrame.HeikinMinute15)
                return "Hm15";
            else if (timeFrame == TimeFrame.HeikinMinute20)
                return "Hm20";
            else if (timeFrame == TimeFrame.HeikinMinute30)
                return "Hm30";
            else if (timeFrame == TimeFrame.HeikinMinute45)
                return "Hm45";
            else if (timeFrame == TimeFrame.HeikinHour)
                return "Hh1";
            else if (timeFrame == TimeFrame.HeikinHour2)
                return "Hh2";
            else if (timeFrame == TimeFrame.HeikinHour3)
                return "Hh3";
            else if (timeFrame == TimeFrame.HeikinHour4)
                return "Hh4";
            else if (timeFrame == TimeFrame.HeikinHour6)
                return "Hh6";
            else if (timeFrame == TimeFrame.HeikinHour8)
                return "Hh8";
            else if (timeFrame == TimeFrame.HeikinHour12)
                return "Hh12";
            else if (timeFrame == TimeFrame.HeikinDaily)
                return "Hd1";
            else if (timeFrame == TimeFrame.HeikinDay2)
                return "Hd2";
            else if (timeFrame == TimeFrame.HeikinDay3)
                return "Hd3";
            else if (timeFrame == TimeFrame.HeikinWeekly)
                return "Hw";
            else if (timeFrame == TimeFrame.HeikinMonthly)
                return "HM";

            // Renko-based timeframes
            else if (timeFrame == TimeFrame.Renko1)
                return "Re1";
            else if (timeFrame == TimeFrame.Renko2)
                return "Re2";
            else if (timeFrame == TimeFrame.Renko3)
                return "Re3";
            else if (timeFrame == TimeFrame.Renko4)
                return "Re4";
            else if (timeFrame == TimeFrame.Renko5)
                return "Re5";
            else if (timeFrame == TimeFrame.Renko6)
                return "Re6";
            else if (timeFrame == TimeFrame.Renko7)
                return "Re7";
            else if (timeFrame == TimeFrame.Renko8)
                return "Re8";
            else if (timeFrame == TimeFrame.Renko9)
                return "Re9";
            else if (timeFrame == TimeFrame.Renko10)
                return "Re10";
            else if (timeFrame == TimeFrame.Renko15)
                return "Re15";
            else if (timeFrame == TimeFrame.Renko20)
                return "Re20";
            else if (timeFrame == TimeFrame.Renko25)
                return "Re25";
            else if (timeFrame == TimeFrame.Renko30)
                return "Re30";
            else if (timeFrame == TimeFrame.Renko35)
                return "Re35";
            else if (timeFrame == TimeFrame.Renko40)
                return "Re40";
            else if (timeFrame == TimeFrame.Renko45)
                return "Re45";
            else if (timeFrame == TimeFrame.Renko50)
                return "Re50";
            else if (timeFrame == TimeFrame.Renko100)
                return "Re100";
            else if (timeFrame == TimeFrame.Renko150)
                return "Re150";
            else if (timeFrame == TimeFrame.Renko200)
                return "Re200";
            else if (timeFrame == TimeFrame.Renko300)
                return "Re300";
            else if (timeFrame == TimeFrame.Renko500)
                return "Re500";
            else if (timeFrame == TimeFrame.Renko800)
                return "Re800";
            else if (timeFrame == TimeFrame.Renko1000)
                return "Re1k";
            else if (timeFrame == TimeFrame.Renko2000)
                return "Re2k";

            // Range-based timeframes
            else if (timeFrame == TimeFrame.Range1)
                return "Ra1";
            else if (timeFrame == TimeFrame.Range2)
                return "Ra2";
            else if (timeFrame == TimeFrame.Range3)
                return "Ra3";
            else if (timeFrame == TimeFrame.Range4)
                return "Ra4";
            else if (timeFrame == TimeFrame.Range5)
                return "Ra5";
            else if (timeFrame == TimeFrame.Range8)
                return "Ra8";
            else if (timeFrame == TimeFrame.Range10)
                return "Ra10";
            else if (timeFrame == TimeFrame.Range20)
                return "Ra20";
            else if (timeFrame == TimeFrame.Range30)
                return "Ra30";
            else if (timeFrame == TimeFrame.Range50)
                return "Ra50";
            else if (timeFrame == TimeFrame.Range80)
                return "Ra80";
            else if (timeFrame == TimeFrame.Range100)
                return "Ra100";
            else if (timeFrame == TimeFrame.Range150)
                return "Ra150";
            else if (timeFrame == TimeFrame.Range200)
                return "Ra200";
            else if (timeFrame == TimeFrame.Range300)
                return "Ra300";
            else if (timeFrame == TimeFrame.Range500)
                return "Ra500";
            else if (timeFrame == TimeFrame.Range800)
                return "Ra800";
            else if (timeFrame == TimeFrame.Range1000)
                return "Ra1k";
            else if (timeFrame == TimeFrame.Range2000)
                return "Ra2k";
            else if (timeFrame == TimeFrame.Range5000)
                return "Ra5k";
            else if (timeFrame == TimeFrame.Range7500)
                return "Ra7.5k";
            else if (timeFrame == TimeFrame.Range10000)
                return "Ra10k";

            // Tick-based timeframes
            else if (timeFrame == TimeFrame.Tick)
                return "T1";
            else if (timeFrame == TimeFrame.Tick2)
                return "T2";
            else if (timeFrame == TimeFrame.Tick3)
                return "T3";
            else if (timeFrame == TimeFrame.Tick4)
                return "T4";
            else if (timeFrame == TimeFrame.Tick5)
                return "T5";
            else if (timeFrame == TimeFrame.Tick6)
                return "T6";
            else if (timeFrame == TimeFrame.Tick7)
                return "T7";
            else if (timeFrame == TimeFrame.Tick8)
                return "T8";
            else if (timeFrame == TimeFrame.Tick9)
                return "T9";
            else if (timeFrame == TimeFrame.Tick10)
                return "T10";
            else if (timeFrame == TimeFrame.Tick15)
                return "T15";
            else if (timeFrame == TimeFrame.Tick20)
                return "T20";
            else if (timeFrame == TimeFrame.Tick25)
                return "T25";
            else if (timeFrame == TimeFrame.Tick30)
                return "T30";
            else if (timeFrame == TimeFrame.Tick40)
                return "T40";
            else if (timeFrame == TimeFrame.Tick50)
                return "T50";
            else if (timeFrame == TimeFrame.Tick60)
                return "T60";
            else if (timeFrame == TimeFrame.Tick80)
                return "T80";
            else if (timeFrame == TimeFrame.Tick90)
                return "T90";
            else if (timeFrame == TimeFrame.Tick100)
                return "T100";
            else if (timeFrame == TimeFrame.Tick150)
                return "T150";
            else if (timeFrame == TimeFrame.Tick200)
                return "T200";
            else if (timeFrame == TimeFrame.Tick250)
                return "T250";
            else if (timeFrame == TimeFrame.Tick300)
                return "T300";
            else if (timeFrame == TimeFrame.Tick500)
                return "T500";
            else if (timeFrame == TimeFrame.Tick750)
                return "T750";
            else if (timeFrame == TimeFrame.Tick1000)
                return "T1k";
            else
                return timeFrame.ToString();
        }

        /// <summary>
        /// Converts short string representation back to TimeFrame (e.g., "m1" -> TimeFrame.Minute)
        /// Returns true if parsing was successful, false if failed
        /// </summary>
        public static bool TryParseFromShortString(string shortString, out TimeFrame timeFrame)
        {
            // Set default value
            timeFrame = TimeFrame.Minute;

            if (string.IsNullOrWhiteSpace(shortString))
                return false;

            // Convert to lowercase and trim for easier matching
            string input = shortString.Trim().ToLower();

            try
            {
                // Time-based timeframes
                switch (input)
                {
                    case "m1": timeFrame = TimeFrame.Minute; return true;
                    case "m2": timeFrame = TimeFrame.Minute2; return true;
                    case "m3": timeFrame = TimeFrame.Minute3; return true;
                    case "m4": timeFrame = TimeFrame.Minute4; return true;
                    case "m5": timeFrame = TimeFrame.Minute5; return true;
                    case "m6": timeFrame = TimeFrame.Minute6; return true;
                    case "m7": timeFrame = TimeFrame.Minute7; return true;
                    case "m8": timeFrame = TimeFrame.Minute8; return true;
                    case "m9": timeFrame = TimeFrame.Minute9; return true;
                    case "m10": timeFrame = TimeFrame.Minute10; return true;
                    case "m15": timeFrame = TimeFrame.Minute15; return true;
                    case "m20": timeFrame = TimeFrame.Minute20; return true;
                    case "m30": timeFrame = TimeFrame.Minute30; return true;
                    case "m45": timeFrame = TimeFrame.Minute45; return true;
                    case "h1": timeFrame = TimeFrame.Hour; return true;
                    case "h2": timeFrame = TimeFrame.Hour2; return true;
                    case "h3": timeFrame = TimeFrame.Hour3; return true;
                    case "h4": timeFrame = TimeFrame.Hour4; return true;
                    case "h6": timeFrame = TimeFrame.Hour6; return true;
                    case "h8": timeFrame = TimeFrame.Hour8; return true;
                    case "h12": timeFrame = TimeFrame.Hour12; return true;
                    case "d1": timeFrame = TimeFrame.Daily; return true;
                    case "d2": timeFrame = TimeFrame.Day2; return true;
                    case "d3": timeFrame = TimeFrame.Day3; return true;
                    case "w": timeFrame = TimeFrame.Weekly; return true;
                    case "mn": timeFrame = TimeFrame.Monthly; return true;

                    // Heikin Ashi timeframes (input is lowercased, so hm1, hh1, hd1, hw, hm match)
                    case "hm1": timeFrame = TimeFrame.HeikinMinute; return true;
                    case "hm2": timeFrame = TimeFrame.HeikinMinute2; return true;
                    case "hm3": timeFrame = TimeFrame.HeikinMinute3; return true;
                    case "hm4": timeFrame = TimeFrame.HeikinMinute4; return true;
                    case "hm5": timeFrame = TimeFrame.HeikinMinute5; return true;
                    case "hm6": timeFrame = TimeFrame.HeikinMinute6; return true;
                    case "hm7": timeFrame = TimeFrame.HeikinMinute7; return true;
                    case "hm8": timeFrame = TimeFrame.HeikinMinute8; return true;
                    case "hm9": timeFrame = TimeFrame.HeikinMinute9; return true;
                    case "hm10": timeFrame = TimeFrame.HeikinMinute10; return true;
                    case "hm15": timeFrame = TimeFrame.HeikinMinute15; return true;
                    case "hm20": timeFrame = TimeFrame.HeikinMinute20; return true;
                    case "hm30": timeFrame = TimeFrame.HeikinMinute30; return true;
                    case "hm45": timeFrame = TimeFrame.HeikinMinute45; return true;
                    case "hh1": timeFrame = TimeFrame.HeikinHour; return true;
                    case "hh2": timeFrame = TimeFrame.HeikinHour2; return true;
                    case "hh3": timeFrame = TimeFrame.HeikinHour3; return true;
                    case "hh4": timeFrame = TimeFrame.HeikinHour4; return true;
                    case "hh6": timeFrame = TimeFrame.HeikinHour6; return true;
                    case "hh8": timeFrame = TimeFrame.HeikinHour8; return true;
                    case "hh12": timeFrame = TimeFrame.HeikinHour12; return true;
                    case "hd1": timeFrame = TimeFrame.HeikinDaily; return true;
                    case "hd2": timeFrame = TimeFrame.HeikinDay2; return true;
                    case "hd3": timeFrame = TimeFrame.HeikinDay3; return true;
                    case "hw": timeFrame = TimeFrame.HeikinWeekly; return true;
                    case "hm": timeFrame = TimeFrame.HeikinMonthly; return true;  // HM lowercased

                    // Renko-based timeframes
                    case "re1": timeFrame = TimeFrame.Renko1; return true;
                    case "re2": timeFrame = TimeFrame.Renko2; return true;
                    case "re3": timeFrame = TimeFrame.Renko3; return true;
                    case "re4": timeFrame = TimeFrame.Renko4; return true;
                    case "re5": timeFrame = TimeFrame.Renko5; return true;
                    case "re6": timeFrame = TimeFrame.Renko6; return true;
                    case "re7": timeFrame = TimeFrame.Renko7; return true;
                    case "re8": timeFrame = TimeFrame.Renko8; return true;
                    case "re9": timeFrame = TimeFrame.Renko9; return true;
                    case "re10": timeFrame = TimeFrame.Renko10; return true;
                    case "re15": timeFrame = TimeFrame.Renko15; return true;
                    case "re20": timeFrame = TimeFrame.Renko20; return true;
                    case "re25": timeFrame = TimeFrame.Renko25; return true;
                    case "re30": timeFrame = TimeFrame.Renko30; return true;
                    case "re35": timeFrame = TimeFrame.Renko35; return true;
                    case "re40": timeFrame = TimeFrame.Renko40; return true;
                    case "re45": timeFrame = TimeFrame.Renko45; return true;
                    case "re50": timeFrame = TimeFrame.Renko50; return true;
                    case "re100": timeFrame = TimeFrame.Renko100; return true;
                    case "re150": timeFrame = TimeFrame.Renko150; return true;
                    case "re200": timeFrame = TimeFrame.Renko200; return true;
                    case "re300": timeFrame = TimeFrame.Renko300; return true;
                    case "re500": timeFrame = TimeFrame.Renko500; return true;
                    case "re800": timeFrame = TimeFrame.Renko800; return true;
                    case "re1k": timeFrame = TimeFrame.Renko1000; return true;
                    case "re2k": timeFrame = TimeFrame.Renko2000; return true;

                    // Range-based timeframes
                    case "ra1": timeFrame = TimeFrame.Range1; return true;
                    case "ra2": timeFrame = TimeFrame.Range2; return true;
                    case "ra3": timeFrame = TimeFrame.Range3; return true;
                    case "ra4": timeFrame = TimeFrame.Range4; return true;
                    case "ra5": timeFrame = TimeFrame.Range5; return true;
                    case "ra8": timeFrame = TimeFrame.Range8; return true;
                    case "ra10": timeFrame = TimeFrame.Range10; return true;
                    case "ra20": timeFrame = TimeFrame.Range20; return true;
                    case "ra30": timeFrame = TimeFrame.Range30; return true;
                    case "ra50": timeFrame = TimeFrame.Range50; return true;
                    case "ra80": timeFrame = TimeFrame.Range80; return true;
                    case "ra100": timeFrame = TimeFrame.Range100; return true;
                    case "ra150": timeFrame = TimeFrame.Range150; return true;
                    case "ra200": timeFrame = TimeFrame.Range200; return true;
                    case "ra300": timeFrame = TimeFrame.Range300; return true;
                    case "ra500": timeFrame = TimeFrame.Range500; return true;
                    case "ra800": timeFrame = TimeFrame.Range800; return true;
                    case "ra1k": timeFrame = TimeFrame.Range1000; return true;
                    case "ra2k": timeFrame = TimeFrame.Range2000; return true;
                    case "ra5k": timeFrame = TimeFrame.Range5000; return true;
                    case "ra7.5k": timeFrame = TimeFrame.Range7500; return true;
                    case "ra10k": timeFrame = TimeFrame.Range10000; return true;

                    // Tick-based timeframes (input is lowercased, so t1, t2, etc. match T1, T2, etc.)
                    case "t1": timeFrame = TimeFrame.Tick; return true;
                    case "t2": timeFrame = TimeFrame.Tick2; return true;
                    case "t3": timeFrame = TimeFrame.Tick3; return true;
                    case "t4": timeFrame = TimeFrame.Tick4; return true;
                    case "t5": timeFrame = TimeFrame.Tick5; return true;
                    case "t6": timeFrame = TimeFrame.Tick6; return true;
                    case "t7": timeFrame = TimeFrame.Tick7; return true;
                    case "t8": timeFrame = TimeFrame.Tick8; return true;
                    case "t9": timeFrame = TimeFrame.Tick9; return true;
                    case "t10": timeFrame = TimeFrame.Tick10; return true;
                    case "t15": timeFrame = TimeFrame.Tick15; return true;
                    case "t20": timeFrame = TimeFrame.Tick20; return true;
                    case "t25": timeFrame = TimeFrame.Tick25; return true;
                    case "t30": timeFrame = TimeFrame.Tick30; return true;
                    case "t40": timeFrame = TimeFrame.Tick40; return true;
                    case "t50": timeFrame = TimeFrame.Tick50; return true;
                    case "t60": timeFrame = TimeFrame.Tick60; return true;
                    case "t80": timeFrame = TimeFrame.Tick80; return true;
                    case "t90": timeFrame = TimeFrame.Tick90; return true;
                    case "t100": timeFrame = TimeFrame.Tick100; return true;
                    case "t150": timeFrame = TimeFrame.Tick150; return true;
                    case "t200": timeFrame = TimeFrame.Tick200; return true;
                    case "t250": timeFrame = TimeFrame.Tick250; return true;
                    case "t300": timeFrame = TimeFrame.Tick300; return true;
                    case "t500": timeFrame = TimeFrame.Tick500; return true;
                    case "t750": timeFrame = TimeFrame.Tick750; return true;
                    case "t1k": timeFrame = TimeFrame.Tick1000; return true;

                    default:
                        return false; // Unknown timeframe string
                }
            }
            catch
            {
                return false; // Parsing failed
            }
        }

        /// <summary>
        /// Parse a comma-separated string of favorite timeframes
        /// Example: "m4,m30,h4,D1,r50,T100" -> List of TimeFrame objects
        /// </summary>
        public static System.Collections.Generic.List<TimeFrame> ParseFavoriteTimeframes(string favoriteTimeframesStr)
        {
            var timeframes = new System.Collections.Generic.List<TimeFrame>();

            if (string.IsNullOrWhiteSpace(favoriteTimeframesStr))
                return timeframes;

            // Split by comma and parse each timeframe
            string[] parts = favoriteTimeframesStr.Split(',');

            foreach (string part in parts)
            {
                if (TryParseFromShortString(part, out TimeFrame timeFrame))
                {
                    timeframes.Add(timeFrame);
                }
            }

            return timeframes;
        }
    }
}