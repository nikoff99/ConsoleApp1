using Newtonsoft.Json;
using JsonSerializer = Newtonsoft.Json.JsonSerializer;

namespace ConsoleApp1 {
    class Recipe {
        public Recipe(int id, string name, string category, double cookingTime, double rating) {
            this.id = id;
            Name = name;
            Category = category;
            CookingTime = cookingTime;
            Rating = rating;
        }

        public int id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public double CookingTime { get; set; }
        public double Rating { get; set; }

        public override string ToString() {
            return $"Id:{id}\nName:{Name}\nCategory:{Category}\nCooking Time:{CookingTime}\nRating:{Rating}";
        }
    }

    class RecipeMenager {
        public List<Recipe> recipes = new List<Recipe>();

        public void AddToMenager(Recipe recipe) {
            if (recipes.Any(x => x.id == recipe.id)) {
                Console.WriteLine("Meal is already using");
                return;
            }

            recipes.Add(recipe);
        }

        public void ShowAllRecipes() {
            foreach (var item in recipes) {
                Console.WriteLine(item);
                Console.WriteLine("____________________________");
            }
        }

        public void SearchById(int searched_id) {
            var recipe = recipes.FirstOrDefault(x => x.id == searched_id);

            if (recipe == null) {
                Console.WriteLine("ID hasn't found");
                return;
            }

            Console.WriteLine(recipe);
        }

        public void UpdateRating(int searched_id, double new_rating) {
            var recipe = recipes.FirstOrDefault(x => x.id == searched_id);

            if (recipe == null) {
                Console.WriteLine("ID hasn't found");
                return;
            }

            recipe.Rating = new_rating;
        }

        public void DeleteRecipe(int searched_id) {
            var recipe = recipes.FirstOrDefault(x => x.id == searched_id);

            if (recipe == null) {
                Console.WriteLine("ID hasn't found");
                return;
            }

            recipes.Remove(recipe);
        }

        public override string ToString() {
            foreach (var item in recipes) {
                Console.WriteLine(item);
                Console.WriteLine("____________________________________");
            }
            return null;
        }

        // ADDED
        public void SortByCookingTime() {
            var sorted = recipes.OrderBy(x => x.CookingTime);

            foreach (var item in sorted) {
                Console.WriteLine(item);
                Console.WriteLine("_______________________");
            }
        }

        public void SortByRating() {
            var sorted = recipes.OrderBy(x => x.Rating);

            foreach (var item in sorted) {
                Console.WriteLine(item);
                Console.WriteLine("_______________________");
            }
        }

        public void FilterByCategory(string category) {
            var filtered = recipes.Where(x => x.Category == category);

            foreach (var item in filtered) {
                Console.WriteLine(item);
                Console.WriteLine("_______________________");
            }
        }

        public void AverageRating() {
            Console.WriteLine(recipes.Average(x => x.Rating));
        }

        public void RecipeCount() {
            Console.WriteLine($"Recipe Count: {recipes.Count()}");
        }
    }

    internal class Program {
        static void MyJsonSerializer(RecipeMenager rm) {
            var serializer = new JsonSerializer();
            using (var sw = new StreamWriter("RecipeList.json")) {
                using (var jw = new JsonTextWriter(sw)) {
                    jw.Formatting = Newtonsoft.Json.Formatting.Indented;
                    serializer.Serialize(jw, rm);
                }
            }
        }

        static RecipeMenager MyJsonDeserializer() {
            RecipeMenager rm = null;
            var serializer = new JsonSerializer();
            using (var sr = new StreamReader("RecipeList.json")) {
                using (var jr = new JsonTextReader(sr)) {
                    rm = serializer.Deserialize<RecipeMenager>(jr);
                }
            }
            return rm;
        }
        static void Main(string[] args) {
            RecipeMenager menager = new RecipeMenager();

            Recipe recipe1 = new Recipe(123, "Dolma", "Isti Yemek", 12, 4.6);
            Recipe recipe2 = new Recipe(321, "Kabab", "Isti Yemek", 24, 4.9);
            Recipe recipe3 = new Recipe(213, "Marojna", "Soyuq Qelyanalti", 5, 4.2);

            menager.AddToMenager(recipe1);
            menager.AddToMenager(recipe2);
            menager.AddToMenager(recipe3);

            ///////////////// Cooking Time
            menager.SortByCookingTime();

            ///////////////// Rating
            menager.SortByRating();

            ///////////////// Category filter
            menager.FilterByCategory("Isti Yemek");

            ///////////////// Average
            menager.AverageRating();

            ///////////////// Recipe Count
            menager.RecipeCount();

            while (true) {
                Console.WriteLine("\n===== RECIPE MANAGER =====");
                Console.WriteLine("1. Add Recipe");
                Console.WriteLine("2. Show All Recipes");
                Console.WriteLine("3. Search By Id");
                Console.WriteLine("4. Update Rating");
                Console.WriteLine("5. Delete Recipe");
                Console.WriteLine("6. Exit");

                Console.Write("Choose: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                if (choice == 1) {
                    Console.Write("Id: ");
                    int id = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Name: ");
                    string name = Console.ReadLine();

                    Console.Write("Category: ");
                    string category = Console.ReadLine();

                    Console.Write("Cooking Time: ");
                    double cookingTime = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Rating: ");
                    double rating = Convert.ToDouble(Console.ReadLine());

                    menager.AddToMenager(new Recipe(id, name, category, cookingTime, rating));
                    MyJsonSerializer(menager);
                }
                else if (choice == 2) {
                    menager.ShowAllRecipes();
                }
                else if (choice == 3) {
                    Console.Write("Enter Id: ");
                    int id = Convert.ToInt32(Console.ReadLine());

                    menager.SearchById(id);
                }
                else if (choice == 4) {
                    Console.Write("Enter Id: ");
                    int id = Convert.ToInt32(Console.ReadLine());

                    Console.Write("New Rating: ");
                    double rating = Convert.ToDouble(Console.ReadLine());

                    menager.UpdateRating(id, rating);
                    MyJsonSerializer(menager);
                }
                else if (choice == 5) {
                    Console.Write("Enter Id: ");
                    int id = Convert.ToInt32(Console.ReadLine());

                    menager.DeleteRecipe(id);
                    MyJsonSerializer(menager);
                }
                else if (choice == 6) {
                    break;
                }
                else {
                    Console.WriteLine("Wrong choice!");
                }
            }

        }
    }
}
