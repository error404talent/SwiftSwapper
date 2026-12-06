
document.addEventListener("DOMContentLoaded", function () {

    // Russian phone number validation for contact and registration forms
    document.querySelectorAll('input[type="tel"]').forEach(function (phone) {

        phone.addEventListener("input", function () {
            let digits = phone.value.replace(/\D/g, "");

            if (digits.startsWith("7")) {
                digits = digits.substring(1);
            }

            phone.value = "+7" + digits.substring(0, 10);
        });

    });

    // Contact form
    const contactForm = document.getElementById("contact-form");

    if (contactForm) {
        contactForm.addEventListener("submit", async function (event) {
            event.preventDefault();

            if (!contactForm.checkValidity()) {
                contactForm.reportValidity();
                return;
            }

               const contactStatus = document.getElementById("contact-form-status");

        const formData = {
            name: document.getElementById("contact-name").value.trim(),
            email: document.getElementById("contact-email").value.trim(),
            phone: document.getElementById("contact-phone").value.trim(),
            topic: document.getElementById("contact-topic").value,
            message: document.getElementById("contact-message").value.trim(),
            consent: contactForm.querySelector('[name="consent"]').checked
        };

        contactStatus.textContent = "Отправка...";

        try {
            const response = await fetch(
                "https://localhost:7156/api/CallbackRequests",
                {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/json"
                    },
                    body: JSON.stringify(formData)
                }
            );

            const result = await response.json();

            if (!response.ok) {
                throw new Error(result.message || "Ошибка отправки.");
            }

            contactStatus.textContent =
                "Спасибо! Ваша заявка успешно отправлена.";

            contactForm.reset();

        } catch (error) {
            console.error("Contact form error:", error);

            contactStatus.textContent =
                "Не удалось отправить заявку. Попробуйте ещё раз.";
        }
    
        });
    }

    // Login form
const loginForm = document.getElementById("login-form");

if (loginForm) {
    loginForm.addEventListener("submit", async function (event) {
        event.preventDefault();

        if (!loginForm.checkValidity()) {
            loginForm.reportValidity();
            return;
        }

        const status = document.getElementById("login-status");

        status.textContent = "Выполняется вход...";

        try {
            const response = await fetch(
                "https://localhost:7156/api/Auth/login",
                {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/json"
                    },
                    credentials: "include",
                    body: JSON.stringify({
                        email: document.getElementById("login-email").value,
                        password: document.getElementById("login-password").value,
                        rememberMe: false
                    })
                }
            );

            const data = await response.json();

            if (!response.ok) {
                status.textContent =
                    data.message || "Неверная почта или пароль.";
                return;
            }

            status.textContent = "Вход выполнен успешно!";

            window.location.href = "index.html";
        } catch (error) {
            status.textContent =
                "Не удалось подключиться к серверу. Попробуйте позже.";
        }
    });
}
    // Registration form
    const registrationForm = document.getElementById("registration-form");

    if (registrationForm) {
        registrationForm.addEventListener("submit",async function (event) {
            event.preventDefault();

            if (!registrationForm.checkValidity()) {
                registrationForm.reportValidity();
                return;
            }

            const password = document.getElementById("register-password").value;
            const confirmPassword = document.getElementById("register-confirm-password");
            const status = document.getElementById("registration-status");

            if (password !== confirmPassword.value) {
                confirmPassword.setCustomValidity("Пароли не совпадают.");
                confirmPassword.reportValidity();
                return;
            }

            confirmPassword.setCustomValidity("");

            status.textContent =
                "Выполняется регистрация...";

         try {
            const response = await fetch(
                "https://localhost:7156/api/Auth/register",
                {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/json"
                    },
                    credentials: "include",
                    body: JSON.stringify({
                        name: document.getElementById("register-name").value,
                        email: document.getElementById("register-email").value,
                        password: password,
                        confirmPassword: confirmPassword.value
                    })
                }
            );


             const data = await response.json();

            if (!response.ok) {
                status.textContent =
                    data.message || "Не удалось зарегистрироваться.";
                return;
            }

             status.textContent = "Регистрация успешна!";

            registrationForm.reset();

        } catch (error) {
            status.textContent =
                "Не удалось подключиться к серверу.";
        }
        
        });

        const confirmPassword =
            document.getElementById("register-confirm-password");

        confirmPassword.addEventListener("input", function () {
            confirmPassword.setCustomValidity("");
        });
    }

});
