using System;
using System.Linq;

namespace PetShopApp
{
    public class PetShop
    {
        public Cat[] Cats { get; private set; } = Array.Empty<Cat>();
        public Dog[] Dogs { get; private set; } = Array.Empty<Dog>();
        public Bird[] Birds { get; private set; } = Array.Empty<Bird>();
        public Fish[] Fishes { get; private set; } = Array.Empty<Fish>();

        // Heyvan əlavə etmək üçün köməkçi metodlar
        public void AddCat(Cat cat) => Cats = Cats.Append(cat).ToArray();
        public void AddDog(Dog dog) => Dogs = Dogs.Append(dog).ToArray();
        public void AddBird(Bird bird) => Birds = Birds.Append(bird).ToArray();
        public void AddFish(Fish fish) => Fishes = Fishes.Append(fish).ToArray();

        // Ləqəbə görə heyvanı bütün massivlərdən axtarıb silmək
        public bool RemoveByNickName(string nickname)
        {
            int initialCount = Cats.Length + Dogs.Length + Birds.Length + Fishes.Length;

            Cats = Cats.Where(c => !c.Nickname.Equals(nickname, StringComparison.OrdinalIgnoreCase)).ToArray();
            Dogs = Dogs.Where(d => !d.Nickname.Equals(nickname, StringComparison.OrdinalIgnoreCase)).ToArray();
            Birds = Birds.Where(b => !b.Nickname.Equals(nickname, StringComparison.OrdinalIgnoreCase)).ToArray();
            Fishes = Fishes.Where(f => !f.Nickname.Equals(nickname, StringComparison.OrdinalIgnoreCase)).ToArray();

            int finalCount = Cats.Length + Dogs.Length + Birds.Length + Fishes.Length;

            if (finalCount < initialCount)
            {
                Console.WriteLine($"'{nickname}' ləqəbli heyvan PetShop-dan silindi (satıldı).");
                return true;
            }

            Console.WriteLine($"'{nickname}' ləqəbli heyvan tapılmadı.");
            return false;
        }

        // Bütün heyvanları tək bir siyahı kimi qaytarır
        private Animal[] GetAllAnimals()
        {
            return Cats.Cast<Animal>()
                .Concat(Dogs)
                .Concat(Birds)
                .Concat(Fishes)
                .ToArray();
        }

        // Əlavə: Ləqəbə görə heyvanı tapmaq (Tom oyunu kimi idarə etmək üçün)
        public Animal FindByNickName(string nickname)
        {
            return GetAllAnimals().FirstOrDefault(a => a.Nickname.Equals(nickname, StringComparison.OrdinalIgnoreCase));
        }

        // Sistemdə ümumi nə qədər yemək yedizdirildiyini hesablayır
        public int GetTotalMealsFed()
        {
            return GetAllAnimals().Sum(a => a.MealQuantity);
        }

        // Yalnız pişiklərin ümumi qiyməti
        public decimal GetTotalCatsPrice()
        {
            return Cats.Sum(c => c.Price);
        }

        // Bütün heyvanların ümumi qiyməti
        public decimal GetTotalAllAnimalsPrice()
        {
            return GetAllAnimals().Sum(a => a.Price);
        }

        public void ShowAllAnimals()
        {
            Console.WriteLine("\n--- PETSHOP-DAKI BÜTÜN HEYVANLAR ---");
            foreach (var animal in GetAllAnimals())
            {
                Console.WriteLine(animal);
            }
            Console.WriteLine("------------------------------------\n");
        }
    }
}