using System;

namespace AnimalsLib
{
    [Comment("Cow class representing a domesticated bovine")]    
    public class Cow : Animal
    {
        public Cow()
        {
            WhatAnimal = "Cow";
            Name = "Bessie";
            Classification = eClassificationAnimal.Herbivores;
        }

        public override eFavoriteFood GetFavouriteFood() => eFavoriteFood.Plants;

        public override string SayHello() => $"{Name} the {WhatAnimal} says Moo!";
    }
}

