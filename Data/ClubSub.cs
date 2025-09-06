namespace SubHero.Data
{
    /// <summary>
    /// The definition of the ClubSub class
    /// </summary>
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
        /// Whether this sandwich contains Bacon
        /// </summary>
        public bool Bacon { get; set; } = true;

        /// <summary>
        /// Whether this sandwich contains Cheddarchese
        /// </summary>
        public bool CheddarCheese { get; set; } = true;

        /// <summary>
        /// Whether this sandwich contains Chipotlemayo
        /// </summary>
        public bool ChipotleMayo { get; set; } = true;

        /// <summary>
        /// Whether this sandwich contains Lettuce
        /// </summary>
        public bool Lettuce { get; set; } = true;

        /// <summary>
        /// Whether this sandwich contains Tomato
        /// </summary>
        public bool Tomato { get; set; } = true;

        /// <summary>
        /// Whether this sandwich contains RedOnion
        /// </summary>
        public bool RedOnion { get; set; } = true;

        /// <summary>
        /// Whether this sandwich contains SwissCheese
        /// </summary>
        public bool SwissCheese { get; set; } = false;

        /// <summary>
        /// Whether this sandwich contains Avocado
        /// </summary>
        public bool Avocado { get; set; } = false;


        /// <summary>
        /// The price of this sandwich
        /// </summary>
        public decimal Price
        {
            get
            {
                decimal cost = 8.99m;

                // Extra $1.00 if both cheeses
                if (SwissCheese && CheddarCheese)
                    cost += 1.00m;

                // Extra $1.00 if avocado
                if (Avocado)
                    cost += 1.00m;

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
                if (Turkey) cals += 80;
                if (Ham) cals += 80;
                if (Bacon) cals += 100;
                if (CheddarCheese) cals += 80;
                if (SwissCheese) cals += 80;
                if (ChipotleMayo) cals += 100;
                if (Lettuce) cals += 5;
                if (Tomato) cals += 10;
                if (RedOnion) cals += 5;
                if (Avocado) cals += 100;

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

                // Holds for excluded default toppings
                if (!Turkey) instructions.Add("Hold Turkey");
                if (!Ham) instructions.Add("Hold Ham");
                if (!Bacon) instructions.Add("Hold Bacon");
                if (!CheddarCheese) instructions.Add("Hold Cheddar Cheese");
                if (!ChipotleMayo) instructions.Add("Hold Chipotle Mayo");
                if (!Lettuce) instructions.Add("Hold Lettuce");
                if (!Tomato) instructions.Add("Hold Tomato");
                if (!RedOnion) instructions.Add("Hold Red Onion");

                // Adds for optional toppings
                if (SwissCheese) instructions.Add("Add Swiss Cheese");
                if (Avocado) instructions.Add("Add Avocado");
                return instructions;
            }
        }
    }
}