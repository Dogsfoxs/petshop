using System;

namespace PetShopApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            PetShop shop = new PetShop();

            // Başlanğıc heyvanlar
            shop.AddCat(new Cat("Tom", 1.0, "Erkək", 150, "Boz"));
            shop.AddCat(new Cat("Məstan", 0.5, "Dişi", 120, "Ağ"));
            shop.AddDog(new Dog("Rex", 2.0, "Erkək", 300, "Alman Çoban İti"));
            shop.AddBird(new Bird("Şəngül", 0.3, "Dişi", 50, true));
            shop.AddFish(new Fish("Nemo", 0.2, "Erkək", 25, "Duzlu su"));

            while (true)
            {
                Console.WriteLine("=== PETSHOP İDARƏETMƏ SİSTEMİ ===");
                Console.WriteLine("1. Bütün heyvanlara bax");
                Console.WriteLine("2. Heyvan seç və onunla vaxt keçir (Tom oyunu kimi)");
                Console.WriteLine("3. Yeni heyvan əlavə et");
                Console.WriteLine("4. Ləqəbə görə heyvanı sil (RemoveByNickName)");
                Console.WriteLine("5. Ümumi statistika (Yemək sayı və Qiymətlər)");
                Console.WriteLine("0. Çıxış");
                Console.Write("Seçiminiz: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        shop.ShowAllAnimals();
                        break;

                    case "2":
                        InteractWithAnimal(shop);
                        break;

                    case "3":
                        AddNewAnimalMenu(shop);
                        break;

                    case "4":
                        Console.Write("Silinəcək heyvanın ləqəbini daxil edin: ");
                        string delName = Console.ReadLine();
                        shop.RemoveByNickName(delName);
                        break;

                    case "5":
                        Console.WriteLine($"Ümumi yedizdirilən yemək sayı (Bütün heyvanlar): {shop.GetTotalMealsFed()} dəfə");
                        Console.WriteLine($"Pişiklərin ümumi dəyəri: {shop.GetTotalCatsPrice()} AZN");
                        Console.WriteLine($"Bütün heyvanların ümumi dəyəri: {shop.GetTotalAllAnimalsPrice()} AZN\n");
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Yanlış seçim!\n");
                        break;
                }
            }
        }

        static void InteractWithAnimal(PetShop shop)
        {
            Console.Write("Oynamaq/baxmaq istədiyiniz heyvanın ləqəbini yazın (məs: Tom): ");
            string name = Console.ReadLine();
            Animal animal = shop.FindByNickName(name);

            if (animal == null)
            {
                Console.WriteLine("Bu ləqəbdə heyvan tapılmadı!\n");
                return;
            }

            while (true)
            {
                Console.WriteLine($"\n>>> Seçilmiş heyvan: {animal.Nickname} | Enerji: {animal.Energy}% | Yaş: {animal.Age} | Qiymət: {animal.Price} AZN <<<");
                Console.WriteLine("1. Yemək ver - Eat()");
                Console.WriteLine("2. Oynat - Play()");
                Console.WriteLine("3. Yatızdır - Sleep()");
                Console.WriteLine("4. Səs çıxar - MakeSound()");
                Console.WriteLine("0. Əsas menyuya qayıt");
                Console.Write("Əməliyyat: ");

                string action = Console.ReadLine();
                Console.WriteLine();

                if (action == "1") animal.Eat();
                else if (action == "2") animal.Play();
                else if (action == "3") animal.Sleep();
                else if (action == "4") animal.MakeSound();
                else if (action == "0") break;
            }
        }

        static void AddNewAnimalMenu(PetShop shop)
        {
            Console.WriteLine("Növ seçin: 1-Pişik, 2-İt, 3-Quş, 4-Balıq");
            string type = Console.ReadLine();

            Console.Write("Ləqəb: ");
            string nick = Console.ReadLine();
            Console.Write("Yaş: ");
            double age = double.Parse(Console.ReadLine());
            Console.Write("Cins (Erkək/Dişi): ");
            string gender = Console.ReadLine();
            Console.Write("Qiymət (AZN): ");
            decimal price = decimal.Parse(Console.ReadLine());

            if (type == "1") shop.AddCat(new Cat(nick, age, gender, price, "Qara"));
            else if (type == "2") shop.AddDog(new Dog(nick, age, gender, price, "Qarışıq"));
            else if (type == "3") shop.AddBird(new Bird(nick, age, gender, price, false));
            else if (type == "4") shop.AddFish(new Fish(nick, age, gender, price, "Şirin su"));

            Console.WriteLine("Heyvan uğurla əlavə edildi!\n");
        }
    }
}