// Load Categories

async function loadCategories()
{
    try
    {
        const response =
            await fetch("/api/Category");

        const categories =
            await response.json();

        let rows = "";

        categories.forEach(category =>
        {
            rows += `
            <tr>
                <td>${category.categoryId}</td>
                <td>${category.categoryName}</td>
                <td>
                    <button onclick="deleteCategory(${category.categoryId})">
                        Delete
                    </button>
                </td>
            </tr>
            `;
        });

        document.getElementById("categoryTableBody")
            .innerHTML = rows;
    }
    catch(error)
    {
        console.log(error);
    }
}

// Add Category

async function addCategory()
{
    const categoryName =
        document.getElementById("categoryName").value;

    const category =
    {
        categoryName: categoryName
    };

    await fetch("/api/Category",
    {
        method: "POST",

        headers:
        {
            "Content-Type":"application/json"
        },

        body: JSON.stringify(category)
    });

    location.reload();
}

// Delete Category

async function deleteCategory(id)
{
    await fetch(`/api/Category/${id}`,
    {
        method:"DELETE"
    });

    location.reload();
}

loadCategories();