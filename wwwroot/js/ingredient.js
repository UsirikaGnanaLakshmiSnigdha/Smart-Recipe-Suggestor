// Load Ingredients

async function loadIngredients()
{
    const response =
        await fetch("/api/Ingredient");

    const ingredients =
        await response.json();

    let html = "";

    ingredients.forEach(item =>
    {
        html += `
        <label>

        <input
        type="checkbox"
        value="${item.ingredientId}">

        ${item.ingredientName}

        </label>

        <br>
        `;
    });

    document.getElementById(
        "ingredientContainer"
    ).innerHTML = html;
}

// Add Ingredient

async function addIngredient()
{
    const ingredientName =
        document.getElementById("ingredientName").value;

    const ingredient =
    {
        ingredientName: ingredientName
    };

    await fetch("/api/Ingredient",
    {
        method:"POST",

        headers:
        {
            "Content-Type":"application/json"
        },

        body: JSON.stringify(ingredient)
    });

    location.reload();
}

// Delete Ingredient

async function deleteIngredient(id)
{
    await fetch(`/api/Ingredient/${id}`,
    {
        method:"DELETE"
    });

    location.reload();
}

loadIngredients();