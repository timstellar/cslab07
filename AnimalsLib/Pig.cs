using System;

namespace AnimalsLib
{
    [Comment("Pig class representing a farm pig")]    
    public class Pig : Animal
    {
        public Pig()
        {
            WhatAnimal = "Pig";
            Name = "Porky";
            Classification = eClassificationAnimal.Omnivores;
        }

        public override eFavoriteFood GetFavouriteFood() => eFavoriteFood.Everything;

        public override string SayHello() => $"{Name} the {WhatAnimal} oinks!";
    }
}

