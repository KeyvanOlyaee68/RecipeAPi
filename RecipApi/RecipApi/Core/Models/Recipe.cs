namespace RecipApi.Core.Models
{
    public class Recipe
    {
        public Guid Id { get; set; } = new Guid();
        public string Title { get; set; }
        public int Calories { get; set; }
        public float Protein { get; set; }
        public float Carbs { get; set; }
        public float Fat { get; set; }
    
    }
}
