
const API_URL = "https://localhost:7156";

let editingCourseId = null;
let currentCourseImage = "";

document.addEventListener("DOMContentLoaded", function () {
    loadAdminCourses();
});

async function loadAdminCourses() {
    const container = document.getElementById("admin-course-list");
    const status = document.getElementById("admin-course-status");

    try {
        const response = await fetch(`${API_URL}/api/admin/courses`, {
            credentials: "include"
        });

        if (response.status === 401 || response.status === 403) {
            window.location.href = "login.html";
            return;
        }

        if (!response.ok) {
            status.textContent = "Не удалось загрузить курсы.";
            return;
        }

      const courses = await response.json();

container.innerHTML = "";

if (courses.length === 0) {
    container.textContent = "Курсы не найдены.";
    return;
}

courses.forEach(course => {
    const card = document.createElement("div");
    card.className = "admin-course";

   card.innerHTML = `

    <div class="admin-course__main">
        <img
            class="admin-course__image"
            src="${course.image ? new URL(course.image, API_URL).href : 'images/course-placeholder.jpg'}"
            alt="${course.name}"
            onerror="this.style.display='none'"
        >

    <div class="admin-course__info">
        <h3>${course.name}</h3>
        <p>${course.category}</p>
        <p>${course.price} ₽</p>
        <p>${course.available ? "Активен" : "Скрыт"}</p>
    </div>
</div>

    <div class="admin-course__actions">
        <button type="button"
                class="button button--outline"
                onclick="editCourse(${course.id})">
            Редактировать
        </button>

        <button type="button"
                class="button button--danger"
                onclick="deleteCourse(${course.id})">
            Удалить
        </button>
    </div>
`;

    container.appendChild(card);
});

    } catch (error) {
        status.textContent = "Ошибка подключения к серверу.";
    }
}



async function deleteCourse(courseId) {
    const confirmed = confirm("Вы действительно хотите удалить этот курс?");

    if (!confirmed) {
        return;
    }

    const status = document.getElementById("admin-course-status");

    try {
        const response = await fetch(`${API_URL}/api/admin/courses/${courseId}`, {
            method: "DELETE",
            credentials: "include"
        });

        if (response.status === 401) {
            window.location.href = "login.html";
            return;
        }

        if (response.status === 403) {
            status.textContent = "У вас нет прав для удаления курсов.";
            return;
        }

        if (!response.ok) {
            status.textContent = "Не удалось удалить курс.";
            return;
        }

        status.textContent = "Курс успешно удалён!";

        await loadAdminCourses();

    } catch (error) {
        status.textContent = "Ошибка подключения к серверу.";
    }
}


document.getElementById("course-image").addEventListener("change", function () {
    const file = this.files[0];
    const preview = document.getElementById("course-image-preview");

    if (!file) {
        preview.src = "";
        preview.hidden = true;
        return;
    }

    if (!file.type.startsWith("image/")) {
        alert("Пожалуйста, выберите изображение.");
        this.value = "";
        preview.hidden = true;
        return;
    }

    preview.src = URL.createObjectURL(file);
    preview.hidden = false;
});

document.getElementById("add-course-button").addEventListener("click", function () {
    const form = document.getElementById("admin-course-form");

    form.hidden = false;

    document.getElementById("course-form-title").textContent = "Добавить курс";
    loadCategories();
});


async function loadCategories() {
    const select = document.getElementById("course-category");

    try {
        const response = await fetch(`${API_URL}/api/admin/categories`, {
            credentials: "include"
        });

        if (!response.ok) {
            console.error("Failed to load categories.");
            return;
        }

        const categories = await response.json();

        select.innerHTML = '<option value="">Выберите категорию</option>';

        categories.forEach(category => {
            const option = document.createElement("option");

            option.value = category.id;
            option.textContent = category.name;

            select.appendChild(option);
        });

    } catch (error) {
        console.error("Category loading error:", error);
    }
}


document.getElementById("course-form").addEventListener("submit", async function (event) {
    event.preventDefault();

    const status = document.getElementById("admin-course-status");
    const imageFile = document.getElementById("course-image").files[0];

    try {
        let imageUrl = currentCourseImage;

        // Upload image first
        if (imageFile) {
            const formData = new FormData();
            formData.append("file", imageFile);

            const uploadResponse = await fetch(
                `${API_URL}/api/admin/course-images/upload`,
                {
                    method: "POST",
                    credentials: "include",
                    body: formData
                }
            );

            if (!uploadResponse.ok) {
                status.textContent = "Не удалось загрузить изображение.";
                return;
            }

            const uploadResult = await uploadResponse.json();
            imageUrl = uploadResult.imageUrl;
        }

        // Create course
        const courseData = {
            name: document.getElementById("course-name").value.trim(),
            alias: document.getElementById("course-alias").value.trim(),
            categoryId: Number(document.getElementById("course-category").value),
            shortDescription: document.getElementById("course-short-description").value.trim(),
            description: document.getElementById("course-description").value.trim(),
            price: Number(document.getElementById("course-price").value),
            image: imageUrl,
            available: document.getElementById("course-available").checked
        };

       const response = await fetch(
    editingCourseId
        ? `${API_URL}/api/admin/courses/${editingCourseId}`
        : `${API_URL}/api/admin/courses`,
    {
        method: editingCourseId ? "PUT" : "POST",
            headers: {
                "Content-Type": "application/json"
            },
            credentials: "include",
            body: JSON.stringify(courseData)
        });

        if (response.status === 401) {
            window.location.href = "login.html";
            return;
        }

        if (response.status === 403) {
            status.textContent = "У вас нет прав для добавления курсов.";
            return;
        }

        if (!response.ok) {
            const error = await response.json();
            status.textContent = error.message || "Не удалось создать курс.";
            return;
        }

        status.textContent = "Курс успешно добавлен!";

        document.getElementById("course-form").reset();
        document.getElementById("course-image-preview").hidden = true;
        document.getElementById("admin-course-form").hidden = true;

        editingCourseId = null;
        currentCourseImage = "";

        await loadAdminCourses();

    } catch (error) {
        status.textContent = "Ошибка подключения к серверу.";
        console.error(error);
    }
});


async function editCourse(courseId) {
    const status = document.getElementById("admin-course-status");

    try {
        const response = await fetch(`${API_URL}/api/admin/courses`, {
            credentials: "include"
        });

        if (!response.ok) {
            status.textContent = "Не удалось загрузить данные курса.";
            return;
        }

        const courses = await response.json();
        const course = courses.find(c => c.id === courseId);

        if (!course) {
            status.textContent = "Курс не найден.";
            return;
        }

        editingCourseId = course.id;
        currentCourseImage = course.image || "";

        await loadCategories();

        document.getElementById("course-form-title").textContent = "Редактировать курс";

        document.getElementById("course-name").value = course.name;
        document.getElementById("course-alias").value = course.alias;

        const categorySelect = document.getElementById("course-category");

        const category = Array.from(categorySelect.options)
            .find(option => option.textContent === course.category);

        categorySelect.value = category ? category.value : "";

        document.getElementById("course-short-description").value =
            course.shortDescription || "";

        document.getElementById("course-description").value =
            course.description || "";

        document.getElementById("course-price").value = course.price;

        document.getElementById("course-available").checked = course.available;

        const preview = document.getElementById("course-image-preview");

        if (currentCourseImage) {
            preview.src = new URL(currentCourseImage, API_URL).href;
            preview.hidden = false;
        } else {
            preview.src = "";
            preview.hidden = true;
        }

        document.getElementById("course-image").value = "";

        document.getElementById("admin-course-form").hidden = false;

    } catch (error) {
        status.textContent = "Ошибка подключения к серверу.";
    }
}

document.getElementById("cancel-course-button").addEventListener("click", function () {
    document.getElementById("course-form").reset();

    document.getElementById("admin-course-form").hidden = true;

    const preview = document.getElementById("course-image-preview");
    preview.src = "";
    preview.hidden = true;

    editingCourseId = null;
    currentCourseImage = "";

    document.getElementById("admin-course-status").textContent = "";
});


