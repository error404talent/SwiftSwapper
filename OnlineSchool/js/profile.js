const API_URL = "https://localhost:7156";

document.addEventListener("DOMContentLoaded", async function () {
    await loadProfile();
    await loadMyFeedback();
    await loadActivityHistory();
});

async function loadProfile() {
    const status = document.getElementById("profile-status");

    try {
        const response = await fetch(`${API_URL}/api/Auth/profile`, {
            method: "GET",
            credentials: "include"
        });

        if (response.status === 401) {
            window.location.href = "login.html";
            return;
        }

        if (!response.ok) {
            status.textContent = "Не удалось загрузить профиль.";
            return;
        }

        const user = await response.json();

        document.getElementById("profile-name").value = user.name || "";
        document.getElementById("profile-email").value = user.email || "";

    } catch (error) {
        status.textContent = "Ошибка подключения к серверу.";
    }
}

document.getElementById("profile-form").addEventListener("submit", async function (event) {
    event.preventDefault();

    const status = document.getElementById("profile-status");

    try {
        const response = await fetch(`${API_URL}/api/Auth/profile`, {
            method: "PUT",
            headers: {
                "Content-Type": "application/json"
            },
            credentials: "include",
            body: JSON.stringify({
                name: document.getElementById("profile-name").value
            })
        });

        const data = await response.json();

        if (!response.ok) {
            status.textContent = data.message || "Не удалось сохранить изменения.";
            return;
        }

        status.textContent = "Профиль успешно обновлён!";

    } catch (error) {
        status.textContent = "Ошибка подключения к серверу.";
    }
});

document.getElementById("password-form").addEventListener("submit", async function (event) {
    event.preventDefault();

    const status = document.getElementById("password-status");

    try {
        const response = await fetch(`${API_URL}/api/Auth/change-password`, {
            method: "PUT",
            headers: {
                "Content-Type": "application/json"
            },
            credentials: "include",
            body: JSON.stringify({
                currentPassword: document.getElementById("current-password").value,
                newPassword: document.getElementById("new-password").value
            })
        });

        const data = await response.json();

        if (!response.ok) {
            status.textContent = data.message || "Не удалось изменить пароль.";
            return;
        }

        status.textContent = "Пароль успешно изменён!";
        document.getElementById("password-form").reset();

    } catch (error) {
        status.textContent = "Ошибка подключения к серверу.";
    }
});

async function loadMyFeedback() {
    const container = document.getElementById("my-feedback");

    try {
        const response = await fetch(`${API_URL}/api/Feedback/my-feedback`, {
            credentials: "include"
        });

        if (!response.ok) {
            container.textContent = "Не удалось загрузить отзывы.";
            return;
        }

        const feedbackList = await response.json();

        if (feedbackList.length === 0) {
            container.textContent = "У вас пока нет отзывов.";
            return;
        }

        container.innerHTML = "";

        feedbackList.forEach(feedback => {
            const item = document.createElement("div");

            const subject = document.createElement("h3");
            subject.textContent = feedback.subject;

            const message = document.createElement("p");
            message.textContent = feedback.message;

            const rating = document.createElement("p");
            rating.textContent = `Оценка: ${feedback.rating}/5`;

            const status = document.createElement("p");
            status.textContent = `Статус: ${feedback.status}`;

            item.append(subject, message, rating, status);
            container.appendChild(item);
        });

    } catch (error) {
        container.textContent = "Ошибка подключения к серверу.";
    }
}

async function loadActivityHistory() {
    const container = document.getElementById("activity-history");

    try {
        const response = await fetch(`${API_URL}/api/Actions`, {
            credentials: "include"
        });

        if (!response.ok) {
            container.textContent = "Не удалось загрузить историю активности.";
            return;
        }

        const actions = await response.json();

        if (actions.length === 0) {
            container.textContent = "История активности пока пуста.";
            return;
        }

        container.innerHTML = "";

        actions.forEach(action => {
            const item = document.createElement("div");

            const actionName = document.createElement("h3");
            actionName.textContent = action.action;

            const page = document.createElement("p");
            page.textContent = `Страница: ${action.page || "Не указана"}`;

            const date = document.createElement("p");
            date.textContent = new Date(action.createdAt).toLocaleString("ru-RU");

            item.append(actionName, page, date);
            container.appendChild(item);
        });

    } catch (error) {
        container.textContent = "Ошибка подключения к серверу.";
    }
}

document.getElementById("logout-button").addEventListener("click", async function () {
    try {
        const response = await fetch(`${API_URL}/api/Auth/logout`, {
            method: "POST",
            credentials: "include"
        });

        if (response.ok) {
            window.location.href = "login.html";
        } else {
            alert("Не удалось выйти из аккаунта.");
        }

    } catch (error) {
        alert("Ошибка подключения к серверу.");
    }
});