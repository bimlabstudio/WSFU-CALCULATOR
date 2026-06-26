namespace WsfuCalculator
{
    /// <summary>
    /// Fixture counts for a single residential unit.
    /// WSFU values per FBC Table AP103.3(2).
    /// </summary>
    public class FixtureCount
    {
        public int WaterCloset    { get; set; }   // Inodoro
        public int Lavatory       { get; set; }   // Lavamanos
        public int Shower         { get; set; }   // Ducha
        public int Bathtub        { get; set; }   // Bañera
        public int KitchenSink    { get; set; }   // Fregadero cocina
        public int Dishwasher     { get; set; }   // Lavavajillas
        public int ClothesWasher  { get; set; }   // Lavadora

        /// <summary>
        /// Hose bibbs. FBC R306.4 requires a minimum of 2 per dwelling unit.
        /// Defaults to 2 if not specified.
        /// </summary>
        public int HoseBibb { get; set; } = 2;
    }
}
