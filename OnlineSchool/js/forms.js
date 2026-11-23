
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
        contactForm.addEventListener("submit", function (event) {
            event.preventDefault();

            if (!contactForm.checkValidity()) {
                contactForm.reportValidity();
                return;
            }

            document.getElementById("contact-form-status").textContent =
                "Спасибо! Ваше сообщение проверено в демонстрационном режиме.";

            contactForm.reset();
        });
    }

    // Login form
    const loginForm = document.getElementById("login-form");

    if (loginForm) {
        loginForm.addEventListener("submit", function (event) {
            event.preventDefault();

            if (!loginForm.checkValidity()) {
                loginForm.reportValidity();
                return;
            }

            document.getElementById("login-status").textContent =
                "Демонстрационный вход успешно проверен. Реальная авторизация пока не подключена.";

            loginForm.reset();
        });
    }

    // Registration form
    const registrationForm = document.getElementById("registration-form");

    if (registrationForm) {
        registrationForm.addEventListener("submit", function (event) {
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
                "Демонстрационная регистрация успешно проверена. Создание аккаунта пока не подключено.";

            registrationForm.reset();
        });

        const confirmPassword =
            document.getElementById("register-confirm-password");

        confirmPassword.addEventListener("input", function () {
            confirmPassword.setCustomValidity("");
        });
    }

});
