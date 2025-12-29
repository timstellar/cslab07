using System;

namespace AnimalsLib
{
    [Comment("Base abstract class for animals")]    
    public abstract class Animal
    {
        public string Country { get; set; }
        public bool HideFromOtherAnimals { get; set; }
        public string Name { get; set; }
        public string WhatAnimal { get; set; }
        public eClassificationAnimal Classification { get; set; }

        protected Animal()
        {
            Country = "Unknown";
            HideFromOtherAnimals = false;
            Name = "Unnamed";
            WhatAnimal = "Animal";
            Classification = eClassificationAnimal.Omnivores;
        }

        public void Deconstruct(out string name, out eClassificationAnimal classification)
        {
            name = Name;
            classification = Classification;
        }

        public eClassificationAnimal GetClassificationAnimal() => Classification;

        public abstract eFavoriteFood GetFavouriteFood();

        public virtual string SayHello()
        {
            return $"{Name} the {WhatAnimal} from {Country} says hello.";
        }
    }
}

