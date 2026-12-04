using System;

namespace PetShopApp
{
    public abstract class Animal
    {
        public string Nickname { get; set; }
        public double Age { get; set; } // Hər yeməkdə bir az böyüyür (məs: +0.1)
        public string Gender { get; set; }

        private int _energy;
        public int Energy
        {
            get => _energy;
            protected set => _energy = Math.Clamp(value, 0, 100); // Enerji 0-100 arası qalır
        }

        public decimal Price { get; protected set; }
        public int MealQuantity { get; protected set; } // Neçə dəfə yemək yediyini sayır

        protected Animal(string nickname, double age, string gender, decimal price)
        {
            Nickname = nickname;
            Age = age;
            Gender = gender;
            Price = price;
            Energy = 100; // Başlanğıc enerji tamdır
            MealQuantity = 0;
        }

        public virtual void Eat()
        {
            Energy += 25;
            MealQuantity++;
            Age = Math.Round(Age + 0.1, 1); // Böyüyür
            Price += 15; // Dəyərlənir
            Console.WriteLine($"{Nickname} yemək yedi. Enerji: {Energy}%, Yaş: {Age}, Yeni Qiymət: {Price} AZN");
        }

        public virtual void Sleep()
        {
            Energy += 40;
            Console.WriteLine($"{Nickname} yatdı və dincəldi. Hazırkı enerji: {Energy}%");
        }

        public virtual void Play()
        {
            if (Energy == 0)
            {
                Console.WriteLine($"[XƏBƏRDARLIQ] {Nickname} çox yorğundur (Enerji: 0%)! Məcburi yatmağa gedir...");
                Sleep();
                return;
            }

            Energy -= 30;
            Console.WriteLine($"{Nickname} oynadı! Qalan enerji: {Energy}%");

            // Enerji 0 olan kimi avtomatik yatmağa gedir
            if (Energy == 0)
            {
                Console.WriteLine($"[AVTOMATİK] {Nickname}-in enerjisi bitdi (0%)! Yatmağa gedir...");
                Sleep();
            }
        }

        // Özümüzdən əlavə: Heyvanın səs çıxarması
        public abstract void MakeSound();

        public override string ToString()
        {
            return $"[{GetType().Name}] Ləqəb: {Nickname} | Yaş: {Age} | Cins: {Gender} | Enerji: {Energy}% | Qiymət: {Price} AZN | Yemək sayı: {MealQuantity}";
        }
    }
}