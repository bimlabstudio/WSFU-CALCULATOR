namespace WsfuCalculator
{
    /// <summary>
    /// Water Supply Fixture Units (WSFU) calculator.
    /// Based on Florida Building Code (FBC) Plumbing, Table AP103.3(2).
    /// </summary>
    public static class WsfuCalculator
    {
        // WSFU per fixture — FBC Table AP103.3(2)
        // Index: 0 = Combined, 1 = Cold only, 2 = Hot only
        private static readonly double[] WaterCloset   = { 2.2, 2.2, 0.0 };
        private static readonly double[] Lavatory      = { 0.7, 0.5, 0.5 };
        private static readonly double[] Shower        = { 1.4, 1.0, 1.0 };
        private static readonly double[] Bathtub       = { 1.4, 1.0, 1.0 };
        private static readonly double[] KitchenSink   = { 1.4, 1.0, 1.0 };
        private static readonly double[] Dishwasher    = { 1.4, 0.0, 1.4 };
        private static readonly double[] ClothesWasher = { 1.4, 1.0, 1.0 };
        private static readonly double[] HoseBibb      = { 2.5, 2.5, 0.0 };

        /// <summary>
        /// Calculates combined, cold, and hot WSFU for a fixture set.
        /// </summary>
        public static WsfuResult Calculate(FixtureCount f)
        {
            return new WsfuResult
            {
                Combined = Round(
                    f.WaterCloset   * WaterCloset[0]   +
                    f.Lavatory      * Lavatory[0]      +
                    f.Shower        * Shower[0]        +
                    f.Bathtub       * Bathtub[0]       +
                    f.KitchenSink   * KitchenSink[0]   +
                    f.Dishwasher    * Dishwasher[0]    +
                    f.ClothesWasher * ClothesWasher[0] +
                    f.HoseBibb      * HoseBibb[0]),

                Cold = Round(
                    f.WaterCloset   * WaterCloset[1]   +
                    f.Lavatory      * Lavatory[1]      +
                    f.Shower        * Shower[1]        +
                    f.Bathtub       * Bathtub[1]       +
                    f.KitchenSink   * KitchenSink[1]   +
                    f.Dishwasher    * Dishwasher[1]    +
                    f.ClothesWasher * ClothesWasher[1] +
                    f.HoseBibb      * HoseBibb[1]),

                Hot = Round(
                    f.WaterCloset   * WaterCloset[2]   +
                    f.Lavatory      * Lavatory[2]      +
                    f.Shower        * Shower[2]        +
                    f.Bathtub       * Bathtub[2]       +
                    f.KitchenSink   * KitchenSink[2]   +
                    f.Dishwasher    * Dishwasher[2]    +
                    f.ClothesWasher * ClothesWasher[2] +
                    f.HoseBibb      * HoseBibb[2])
            };
        }

        private static double Round(double value) =>
            System.Math.Round(value, 1);
    }

    public class WsfuResult
    {
        public double Combined { get; set; }
        public double Cold     { get; set; }
        public double Hot      { get; set; }
    }
}
