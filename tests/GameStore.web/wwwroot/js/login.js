
document.getElementById("loginForm").addEventListener("submit", async function (event) {
    event.preventDefault();

    const email = document.getElementById("email").value;
    const password = document.getElementById("password").value;
    const message = document.getElementById("message");

    try {
        const response = await fetch("http://localhost:5080/api/auth/login", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                email: email,
                password: password
            })
        });

        const data = await response.json();

        if (!response.ok) {
            message.textContent = data.message || "Login failed.";
            message.style.color = "red";
            return;
        }

        localStorage.setItem("sessionToken", data.sessionToken);
        localStorage.setItem("userId", data.userId);
        localStorage.setItem("userName", data.name);
        localStorage.setItem("userRole", data.role);

        message.textContent = data.message;
        message.style.color = "green";

    } catch (error) {
        message.textContent = "Could not connect to the server.";
        message.style.color = "red";
        console.error(error);
    }
});
