const API_URL = "https://localhost:7156";

document.addEventListener("DOMContentLoaded", function () {
    loadCart();
});

async function loadCart() {
    const container = document.getElementById("cart-items");
    const totalContainer = document.getElementById("cart-total");

    try {
        const response = await fetch(`${API_URL}/api/Cart`, {
            credentials: "include"
        });

        if (response.status === 401) {
            window.location.href = "login.html";
            return;
        }

        if (!response.ok) {
            container.textContent = "Не удалось загрузить корзину.";
            return;
        }

        const items = await response.json();
        console.log(items);
        document.getElementById("cart-count").textContent = items.length;

        container.innerHTML = "";
        totalContainer.innerHTML = "";

        if (items.length === 0) {
            container.textContent = "Ваша корзина пуста.";
            return;
        }

        let total = 0;

        items.forEach(item => {
            const card = document.createElement("div");
            card.className = "cart-item";

            const name = document.createElement("h3");
            name.textContent = item.courseName;
            name.className = "cart-item__name";

            const price = document.createElement("p");
            price.textContent = `Цена: ${item.price}`;
            price.className = "cart-item__price";

            const removeButton = document.createElement("button");
removeButton.textContent = "Удалить";
removeButton.className = "button button--outline cart-item__remove";

removeButton.addEventListener("click", function () {
    removeCartItem(item.id);
});

           card.append(name, price, removeButton);
            container.appendChild(card);

            total += Number(item.price);
        });

        totalContainer.textContent = `${total.toFixed(2)} ₽`;

    } catch (error) {
        container.textContent = "Ошибка подключения к серверу.";
    }
}

async function removeCartItem(cartItemId) {
    try {
        const response = await fetch(`${API_URL}/api/Cart/${cartItemId}`, {
            method: "DELETE",
            credentials: "include"
        });

        if (!response.ok) {
            alert("Не удалось удалить курс из корзины.");
            return;
        }

        await loadCart();

    } catch (error) {
        alert("Ошибка подключения к серверу.");
    }
}

document.getElementById("checkout-button").addEventListener("click", function () {
    const status = document.getElementById("cart-status");

    status.textContent = "Ваша заявка успешно отправлена! Мы свяжемся с вами в ближайшее время.";
});