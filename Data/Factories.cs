using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SubHero.Data.Drinks;
using SubHero.Data.Entrees;
using SubHero.Data.Sides;

namespace SubHero.Data
{
    public static class Factories
    {
        public static Side NewSide(string name) => name switch
        {
            "Chips" => new Chips(),
            "Side Salad" => new SideSalad(),
            "Cookies" => new Cookies(),
            "Apple" => new Apple(),
            _ => new Chips(),
        };

        public static Drink NewDrink(string name) => name switch
        {
            "Fountain Drink" => new FountainDrink(),
            "Iced Tea" => new IcedTea(),
            "Lemonade" => new Lemonade(),
            _ => new FountainDrink(),
        };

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
