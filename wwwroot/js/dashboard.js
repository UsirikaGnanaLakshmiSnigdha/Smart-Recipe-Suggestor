// Dashboard Counts

async function loadDashboard()
{
    try
    {
        const categoryResponse =
            await fetch("/api/Category");

        const categories =
            await categoryResponse.json();

        document.getElementById("categoryCount")
            .innerText = categories.length;

        const ingredientResponse =
            await fetch("/api/Ingredient");

        const ingredients =
            await ingredientResponse.json();

        document.getElementById("ingredientCount")
            .innerText = ingredients.length;

        const recipeResponse =
            await fetch("/api/Recipe");

        const recipes =
            await recipeResponse.json();

        document.getElementById("recipeCount")
            .innerText = recipes.length;
    }
    catch(error)
    {
        console.log(error);
    }
}

loadDashboard();