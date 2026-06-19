async function addMapping()
{
    const mapping =
    {
        recipeId:
            parseInt(
                document.getElementById("recipeId").value
            ),

        ingredientId:
            parseInt(
                document.getElementById("ingredientId").value
            )
    };

    await fetch("/api/RecipeIngredient",
    {
        method:"POST",

        headers:
        {
            "Content-Type":"application/json"
        },

        body: JSON.stringify(mapping)
    });

    alert("Mapping Saved");
}