const params =
    new URLSearchParams(
        window.location.search
    );

const recipeId =
    params.get("id");

loadRecipe();

async function loadRecipe()
{
    const response =
        await fetch(
            `/api/Recipe/${recipeId}`
        );

    const recipe =
        await response.json();

    document.getElementById(
        "recipeName"
    ).innerText =
        recipe.recipeName;

    document.getElementById(
        "recipeDescription"
    ).innerText =
        recipe.description;

    document.getElementById(
        "recipeInstructions"
    ).innerText =
        recipe.instructions;

    document.getElementById(
        "recipeImage"
    ).src =
        `/images/recipes/${recipe.imagePath}`;
}