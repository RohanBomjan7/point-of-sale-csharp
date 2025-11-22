using System;
using SubHero.Data.Drinks;
using SubHero.Data.Entrees;
using SubHero.Data.Sides;

namespace SubHero.Data
{
    /// <summary>
    /// Provides centralized factory methods for constructing menu items
    /// (entrée, side, or drink) based on display-name strings.
    /// </summary>
    /// <remarks>
    /// These factories are primarily used by selection controls, view models,
    /// and the <see cref="Combo"/> class when switching items by name.
    /// </remarks>
    public static class Factories
    {
        /// <summary>
        /// Creates a new <see cref="Side"/> instance based on the provided display name.
        /// </summary>
        /// <param name="name">The display name of the side.</param>
        /// <returns>
        /// A matching <see cref="Side"/> instance, or a default <see cref="Chips"/> if no match is found.
        /// </returns>
        public static Side NewSide(string name) => name switch
        {
            "Chips" => new Chips(),
            "Side Salad" => new SideSalad(),
            "Cookies" => new Cookies(),
            "Apple" => new Apple(),
            _ => new Chips(),
        };

        /// <summary>
        /// Creates a new <see cref="Drink"/> instance based on the provided display name.
        /// </summary>
        /// <param name="name">The display name of the drink.</param>
        /// <returns>
        /// A matching <see cref="Drink"/> instance, or a default <see cref="FountainDrink"/>
        /// if no match is found.
        /// </returns>
        public static Drink NewDrink(string name) => name switch
        {
            "Fountain Drink" => new FountainDrink(),
            "Iced Tea" => new IcedTea(),
            "Lemonade" => new Lemonade(),
            _ => new FountainDrink(),
        };

        /// <summary>
        /// Creates a new <see cref="Entree"/> instance based on the provided display name.
        /// </summary>
        /// <param name="name">The display name of the entrée.</param>
        /// <returns>
        /// A matching <see cref="Entree"/> instance, or a default <see cref="CustomSandwich"/>
        /// if no match is found.
        /// </returns>
        public static Entree NewEntree(string name) => name switch
        {
            "Custom Sandwich" => new CustomSandwich(),
            "California Club Wrap" => new CaliforniaClubWrap(),
            "Club Sub" => new ClubSub(),
            "Italian Sub" => new ItalianSub(),
            "Mediterranean Wrap" => new MediterraneanWrap(),
            "Turkey Cranberry Sandwich" => new TurkeyCranberrySandwich(),
            "Veggie Sandwich" => new VeggieSandwich(),
            _ => new CustomSandwich(),
        };
    }
}
