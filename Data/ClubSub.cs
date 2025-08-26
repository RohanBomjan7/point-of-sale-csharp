namespace SubHero.Data
{
    public class ClubSub
    {
        /// <summary>
        /// The name of the ClubSub instance
        /// </summary>
        /// <remarks>
        /// This is an example of an get-only autoproperty with a default value
        /// </remarks>
        public string Name { get; } = "Club Sub";

        /// <summary>
        /// The description of this sandwich
        /// </summary>
        /// <remarks>
        /// This is also a get-only autoproperty, but it was declared using lambda syntax
        /// </remarks>
        public string Description => "Classic club sandwich stacked high";

        /// <summary>
        /// Whether this sandwich contains turkey
        /// </summary>
        public bool Turkey { get; set; } = true;

        /// <summary>
        /// Whether this sandwich contains ham
        /// </summary>
        public bool Ham { get; set; } = true;

        //YOU DO THIS
        //Add properties for other ingredients

        /// <summary>
        /// The price of this sandwich
        /// </summary>
        public decimal Price
        {
            get
            {
                decimal cost = 0m;

                //YOU DO THIS: take customizations into account

                return cost;
            }
        }

        /// <summary>
        /// The total number of calories in this sandwich
        /// </summary>
        public uint Calories
        {
            get
            {
                uint cals = 0;

                //YOU DO THIS: take customizations into account

                return cals;
            }
        }

        /// <summary>
        /// Information for the preparation of this sandwich
        /// </summary>
        public IEnumerable<string> PreparationInformation
        {
            get
            {
                List<string> instructions = new();

                //YOU DO THIS: take customizations into account

                return instructions;
            }
        }
    }
}