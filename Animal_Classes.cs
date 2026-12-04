using System;

namespace PetShopApp
{
    public class Cat : Animal
    {
        public string FurColor { get; set; } // Əlavə xüsusiyyət

        public Cat(string nickname, double age, string gender, decimal price, string furColor)
            : base(nickname, age, gender, price)
        {
            FurColor = furColor;
        }

        public override void MakeSound() => Console.WriteLine($"{Nickname}: Miyav-miyav!");
    }

    public class Dog : Animal
    {
        public string Breed { get; set; } // Cinsi

        public Dog(string nickname, double age, string gender, decimal price, string breed)
            : base(nickname, age, gender, price)
        {
            Breed = breed;
        }

        public override void Play()
        {
            // İtlər oynayanda daha çox enerji itirir (-40)
            if (Energy > 0)
            {
                Energy -= 10; // Base Play() -30 çıxacaq, cəmi -40 olur
            }
            base.Play();
        }

        public override void MakeSound() => Console.WriteLine($"{Nickname}: Hav-hav!");
    }

    public class Bird : Animal
    {
        public bool CanTalk { get; set; }

        public Bird(string nickname, double age, string gender, decimal price, bool canTalk)
            : base(nickname, age, gender, price)
        {
            CanTalk = canTalk;
        }

        public override void MakeSound() => Console.WriteLine(CanTalk ? $"{Nickname}: Salam, necəsən?" : $"{Nickname}: Cik-cik!");
    }

    public class Fish : Animal
    {
        public string WaterType { get; set; } // Şirin su / Duzlu su

        public Fish(string nickname, double age, string gender, decimal price, string waterType)
            : base(nickname, age, gender, price)
        {
            WaterType = waterType;
        }

        public override void MakeSound() => Console.WriteLine($"{Nickname}: (Səssizcə üzür... Blup-blup)");
    }
}