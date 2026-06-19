async function searchRecipes() {
    const ingredients =
        document.getElementById(
            "ingredients"
        ).value;

    const response =
        await fetch(
            `/api/Recipe/Search?ingredients=${ingredients}`
        );

    const recipes =
        await response.json();

    let html = "";

    recipes.forEach(recipe => {
        html += `
<div class="card">

<img
src="/images/recipes/${recipe.imagePath}"
width="200">

<h3>
${recipe.recipeName}
</h3>

<p>
${recipe.description}
</p>
<a href="/pages/recipe-details.html?id=1">
    View Details
</a>

</div>
`;
    });

    document.getElementById(
        "results"
    ).innerHTML = html;
}