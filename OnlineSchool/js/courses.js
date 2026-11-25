const API_URL = "https://localhost:7156";

let allCourses = [];


document.addEventListener("DOMContentLoaded", function () {
    loadCourses();

      document.getElementById("course-search-button")
        .addEventListener("click", searchCourses);

    document.getElementById("course-search")
        .addEventListener("keydown", function (event) {
            if (event.key === "Enter") {
                searchCourses();
            }
        });
});

async function loadCourses(query = "") {
    const container = document.getElementById("course-list");
    const status = document.getElementById("course-status");

    try {
        const response = await fetch(
            query
        ? `${API_URL}/api/Search?q=${encodeURIComponent(query)}`
        :`${API_URL}/api/Courses`

        );

        if (!response.ok) {
            status.textContent = "Не удалось загрузить курсы.";
            return;
        }

        const courses = await response.json();

        allCourses = courses;

        container.innerHTML = "";

        if (courses.length === 0) {
            container.textContent = "Курсы пока не добавлены.";
            return;
        }

        courses.forEach(course => {
            const card = document.createElement("article");
            card.className = "card catalog-course";

            const image = document.createElement("img");
            image.className = "catalog-course__image";
            image.src = course.image
                ? new URL(course.image, API_URL).href
                : "";
            image.alt = course.name;

            const body = document.createElement("div");
            body.className = "catalog-course__body";

            const title = document.createElement("h3");
            title.textContent = course.name;

            const description = document.createElement("p");
            description.textContent = course.shortDescription;

            const category = document.createElement("span");
            category.className = "catalog-course__category";
            category.textContent = course.category;

            const price = document.createElement("p");
            price.textContent = `Цена: ${course.price} ₽`;

           const addButton = document.createElement("button");
addButton.textContent = "Добавить в корзину";
addButton.className = "button button--primary";

addButton.addEventListener("click", function () {
    addToCart(course.id);
});

body.append(category, title, description, price, addButton);
            card.append(image, body);
            container.appendChild(card);
        });

    } catch (error) {
        status.textContent = "Ошибка подключения к серверу.";
    }
}

async function searchCourses() {
    const query = document.getElementById("course-search").value.trim();

    await loadCourses(query);
}

async function addToCart(courseId) {
    const status = document.getElementById("course-status");

    try {
        const response = await fetch(`${API_URL}/api/Cart`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            credentials: "include",
            body: JSON.stringify({
                courseId: courseId
            })
        });

        if (response.status === 401) {
            window.location.href = "login.html";
            return;
        }

        if (!response.ok) {
            status.textContent = "Не удалось добавить курс в корзину.";
            return;
        }

        status.textContent = "Курс добавлен в корзину!";
    } catch (error) {
        status.textContent = "Ошибка подключения к серверу.";
    }
}