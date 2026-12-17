namespace RadPillThreshold
{
    /// <summary>
    /// Translatable strings. Keys are generated from the class path, e.g.
    /// "RadPillThreshold.STRINGS.OPTIONS.RADS.NAME". Translations live in translations/&lt;code&gt;.po.
    /// </summary>
    public static class STRINGS
    {
        public static class OPTIONS
        {
            public static class RADS
            {
                public static LocString NAME = "Rad threshold";
                public static LocString TOOLTIP = "How many rads a Duplicant must have before taking a Rad Pill.\n100 / 300 / 600 rads = minor / major / extreme sickness, 900 = incapacitated.";
            }

            public static class INGESTTIME
            {
                public static LocString NAME = "Pill swallow time (s)";
                public static LocString TOOLTIP = "How many seconds a Duplicant spends swallowing a Rad Pill. The base game uses 10 seconds.";
            }
        }

        public static class PRECONDITIONS
        {
            public static LocString BELOW_RAD_THRESHOLD = "Not enough rads for a Rad Pill (threshold: {0})";
        }
    }
}
