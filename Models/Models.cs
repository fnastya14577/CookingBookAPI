namespace RecipeApi.Models;
public class Category { public int Id {get;set;} public string Name {get;set;} = ""; }
public class Recipe { public int Id {get;set;} public string Name {get;set;} = ""; public int CategoryId {get;set;} public Category Category {get;set;} = null!; }
public class Ingredient { public int Id {get;set;} public string Name {get;set;} = ""; public int RecipeId {get;set;} public Recipe Recipe {get;set;} = null!; }
