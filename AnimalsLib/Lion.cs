using System;

namespace AnimalsLib
{
    [Comment("Lion class representing a big cat predator")]    
    public class Lion : Animal
    {
        public Lion()
        {
            WhatAnimal = "Lion";
            Name = "Simba";
            Classification = eClassificationAnimal.Carnivores;
        }

        public override eFavoriteFood GetFavouriteFood() => eFavoriteFood.Meat;

        public override string SayHello() => $"{Name} the {WhatAnimal} roars!";
    }
}

