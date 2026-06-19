// Load Recipes

async function loadRecipes()
{
    try
    {
        const response =
            await fetch("/api/Recipe");

        const recipes =
            await response.json();

        let rows = "";

        recipes.forEach(recipe =>
        {
            rows += `
            <tr>
                <td>${recipe.recipeId}</td>
                <td>${recipe.recipeName}</td>
                <td>${recipe.categoryId}</td>
                <td>
                    <button onclick="deleteRecipe(${recipe.recipeId})">
                        Delete
                    </button>
                </td>
            </tr>
            `;
        });

        document.getElementById("recipeTableBody")
            .innerHTML = rows;
    }
    catch(error)
    {
        console.log(error);
    }
}

// Add Recipe

async function addRecipe()
{
    const formData =
        new FormData();

    formData.append(
        "file",
        document.getElementById(
            "recipeImage"
        ).files[0]
    );

    const uploadResponse =
        await fetch(
            "/api/Recipe/UploadImage",
            {
                method:"POST",
                body:formData
            }
        );

    const imagePath =
        await uploadResponse.text();

    const recipe =
    {
        recipeName:
            document.getElementById(
                "recipeName"
            ).value,

        description:
            document.getElementById(
                "description"
            ).value,

        instructions:
            document.getElementById(
                "instructions"
            ).value,

        categoryId:
            parseInt(
                document.getElementById(
                    "categorySelect"
                ).value
            ),

        imagePath:imagePath
    };

    await fetch(
        "/api/Recipe",
        {
            method:"POST",

            headers:
            {
                "Content-Type":
                "application/json"
            },

            body:
            JSON.stringify(recipe)
        }
    );

    alert("Recipe Saved");
}
// Delete Recipe

async function deleteRecipe(id)
{
    await fetch(`/api/Recipe/${id}`,
    {
        method:"DELETE"
    });

    location.reload();
}

if(document.getElementById("recipeTableBody"))
{
    loadRecipes();
}

async function loadCategories()
{
    const response =
        await fetch("/api/Category");

    const categories =
        await response.json();

    let html = "";

    categories.forEach(category =>
    {
        html += `
        <option
        value="${category.categoryId}">
        ${category.categoryName}
        </option>
        `;
    });

    document.getElementById(
        "categorySelect"
    ).innerHTML = html;
}